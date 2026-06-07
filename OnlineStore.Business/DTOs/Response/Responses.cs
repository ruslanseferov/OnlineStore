using OnlineStore.Domain.Enums;

namespace OnlineStore.Business.DTOs.Response;

public record CategoryResponse(int Id, string Name, string? Description);

public record ProductResponse(
    int Id, string Name, decimal Price,
    int Stock, decimal DiscountPercent,
    decimal FinalPrice, ProductStatus Status,
    int CategoryId, string CategoryName);

public record CustomerResponse(int Id, string Name, string Email, string? Phone);

public record OrderItemResponse(
    int Id, int ProductId, string ProductName,
    int Quantity, decimal UnitPrice, decimal Subtotal);

public record OrderResponse(
    int Id, DateTime Date, decimal TotalAmount,
    OrderStatus Status, int CustomerId, string CustomerName,
    List<OrderItemResponse> Items);
