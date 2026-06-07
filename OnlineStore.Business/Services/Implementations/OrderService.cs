using OnlineStore.Business.DTOs.Request;
using OnlineStore.Business.DTOs.Response;
using OnlineStore.Business.Exceptions;
using OnlineStore.Business.Services.Interfaces;
using OnlineStore.DataAccess.Repositories.Interfaces;
using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Enums;

namespace OnlineStore.Business.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IOrderItemRepository _itemRepo;
    private readonly IProductRepository _productRepo;
    private readonly ICustomerRepository _customerRepo;

    public OrderService(
        IOrderRepository orderRepo,
        IOrderItemRepository itemRepo,
        IProductRepository productRepo,
        ICustomerRepository customerRepo)
    {
        _orderRepo = orderRepo;
        _itemRepo = itemRepo;
        _productRepo = productRepo;
        _customerRepo = customerRepo;
    }

    // ── CRUD ──────────────────────────────────────────────────────────────────

    public async Task<List<OrderResponse>> GetAllAsync() =>
        (await _orderRepo.GetAllAsync()).Select(o => MapSimple(o)).ToList();

    public async Task<OrderResponse> GetByIdAsync(int id) =>
        MapFull(await FindWithDetailsOrThrow(id));

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest req)
    {
        _ = await _customerRepo.GetByIdAsync(req.CustomerId)
            ?? throw new NotFoundException($"Customer {req.CustomerId} not found.");

        var order = new Order
        {
            CustomerId = req.CustomerId,
            Date = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };
        return MapSimple(await _orderRepo.CreateAsync(order));
    }

    public async Task<OrderResponse> UpdateAsync(int id, CreateOrderRequest req)
    {
        var order = await FindOrThrow(id);
        EnsureEditable(order);

        _ = await _customerRepo.GetByIdAsync(req.CustomerId)
            ?? throw new NotFoundException($"Customer {req.CustomerId} not found.");

        order.CustomerId = req.CustomerId;
        await _orderRepo.UpdateAsync(order);
        return MapFull(await FindWithDetailsOrThrow(id));
    }

    public async Task DeleteAsync(int id)
    {
        var order = await FindWithDetailsOrThrow(id);
        // Restore stock before deleting
        if (order.Status != OrderStatus.Cancelled)
            await RestoreStockAsync(order);
        await _orderRepo.DeleteAsync(order);
    }

    // ── ITEMS ─────────────────────────────────────────────────────────────────

    public async Task<OrderResponse> AddItemAsync(int orderId, AddOrderItemRequest req)
    {
        var order = await FindWithDetailsOrThrow(orderId);
        EnsureEditable(order);

        var product = await _productRepo.GetByIdAsync(req.ProductId)
            ?? throw new NotFoundException($"Product {req.ProductId} not found.");

        if (product.Status == ProductStatus.OutOfStock)
            throw new BusinessRuleException($"Product '{product.Name}' is out of stock.");

        if (product.Stock < req.Quantity)
            throw new BusinessRuleException(
                $"Only {product.Stock} units available for '{product.Name}'.");

        // If item already exists in this order, increase quantity
        var existing = await _itemRepo.GetByOrderAndProductAsync(orderId, req.ProductId);
        if (existing is not null)
        {
            var additionalNeeded = req.Quantity;
            if (product.Stock < additionalNeeded)
                throw new BusinessRuleException(
                    $"Only {product.Stock} additional units available.");

            existing.Quantity += req.Quantity;
            await _itemRepo.UpdateAsync(existing);
        }
        else
        {
            var item = new OrderItem
            {
                OrderId = orderId,
                ProductId = req.ProductId,
                Quantity = req.Quantity,
                UnitPrice = product.FinalPrice   // snapshot at time of order
            };
            await _itemRepo.CreateAsync(item);
        }

        // Deduct stock
        product.Stock -= req.Quantity;
        if (product.Stock == 0)
            product.Status = ProductStatus.OutOfStock;
        await _productRepo.UpdateAsync(product);

        // Recalculate total
        await RecalculateTotalAsync(order);

        return MapFull(await FindWithDetailsOrThrow(orderId));
    }

    public async Task<OrderResponse> RemoveItemAsync(int orderId, int productId)
    {
        var order = await FindWithDetailsOrThrow(orderId);
        EnsureEditable(order);

        var item = await _itemRepo.GetByOrderAndProductAsync(orderId, productId)
            ?? throw new NotFoundException($"Product {productId} is not in order {orderId}.");

        // Restore stock
        var product = await _productRepo.GetByIdAsync(productId);
        if (product is not null)
        {
            product.Stock += item.Quantity;
            if (product.Status == ProductStatus.OutOfStock && product.Stock > 0)
                product.Status = ProductStatus.Active;
            await _productRepo.UpdateAsync(product);
        }

        await _itemRepo.DeleteAsync(item);
        await RecalculateTotalAsync(order);

        return MapFull(await FindWithDetailsOrThrow(orderId));
    }

    // ── STATUS ────────────────────────────────────────────────────────────────

    public async Task<OrderResponse> ChangeStatusAsync(int orderId, ChangeOrderStatusRequest req)
    {
        var order = await FindWithDetailsOrThrow(orderId);
        var oldStatus = order.Status;
        var newStatus = req.NewStatus;

        // Restore stock when cancelling a non-cancelled order
        if (newStatus == OrderStatus.Cancelled && oldStatus != OrderStatus.Cancelled)
            await RestoreStockAsync(order);

        order.Status = newStatus;
        await _orderRepo.UpdateAsync(order);

        return MapFull(await FindWithDetailsOrThrow(orderId));
    }

    // ── PRIVATE HELPERS ───────────────────────────────────────────────────────

    private async Task RecalculateTotalAsync(Order order)
    {
        var fresh = await FindWithDetailsOrThrow(order.Id);
        fresh.TotalAmount = fresh.Items.Sum(i => i.UnitPrice * i.Quantity);
        await _orderRepo.UpdateAsync(fresh);
    }

    private async Task RestoreStockAsync(Order order)
    {
        foreach (var item in order.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product is null) continue;
            product.Stock += item.Quantity;
            if (product.Status == ProductStatus.OutOfStock && product.Stock > 0)
                product.Status = ProductStatus.Active;
            await _productRepo.UpdateAsync(product);
        }
    }

    private static void EnsureEditable(Order order)
    {
        if (order.Status is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new BusinessRuleException(
                $"Cannot modify an order with status '{order.Status}'.");
    }

    private async Task<Order> FindOrThrow(int id) =>
        await _orderRepo.GetByIdAsync(id) ?? throw new NotFoundException($"Order {id} not found.");

    private async Task<Order> FindWithDetailsOrThrow(int id) =>
        await _orderRepo.GetWithDetailsAsync(id) ?? throw new NotFoundException($"Order {id} not found.");

    private static OrderResponse MapFull(Order o) => new(
        o.Id, o.Date, o.TotalAmount, o.Status,
        o.CustomerId, o.Customer?.Name ?? "",
        o.Items.Select(i => new OrderItemResponse(
            i.Id, i.ProductId, i.Product?.Name ?? "",
            i.Quantity, i.UnitPrice, i.UnitPrice * i.Quantity)).ToList());

    private static OrderResponse MapSimple(Order o) => new(
        o.Id, o.Date, o.TotalAmount, o.Status,
        o.CustomerId, o.Customer?.Name ?? "", new List<OrderItemResponse>());
}
