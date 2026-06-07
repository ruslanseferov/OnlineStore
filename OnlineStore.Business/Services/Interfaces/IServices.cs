using OnlineStore.Business.DTOs.Request;
using OnlineStore.Business.DTOs.Response;
using OnlineStore.Domain.Enums;

namespace OnlineStore.Business.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();
    Task<CategoryResponse> GetByIdAsync(int id);
    Task<CategoryResponse> CreateAsync(CategoryRequest request);
    Task<CategoryResponse> UpdateAsync(int id, CategoryRequest request);
    Task DeleteAsync(int id);
}

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync();
    Task<ProductResponse> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(ProductRequest request);
    Task<ProductResponse> UpdateAsync(int id, ProductRequest request);
    Task DeleteAsync(int id);
}

public interface ICustomerService
{
    Task<List<CustomerResponse>> GetAllAsync();
    Task<CustomerResponse> GetByIdAsync(int id);
    Task<CustomerResponse> CreateAsync(CustomerRequest request);
    Task<CustomerResponse> UpdateAsync(int id, CustomerRequest request);
    Task DeleteAsync(int id);
}

public interface IOrderService
{
    Task<List<OrderResponse>> GetAllAsync();
    Task<OrderResponse> GetByIdAsync(int id);
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<OrderResponse> UpdateAsync(int id, CreateOrderRequest request);
    Task DeleteAsync(int id);

    Task<OrderResponse> AddItemAsync(int orderId, AddOrderItemRequest request);
    Task<OrderResponse> RemoveItemAsync(int orderId, int productId);
    Task<OrderResponse> ChangeStatusAsync(int orderId, ChangeOrderStatusRequest request);
}
