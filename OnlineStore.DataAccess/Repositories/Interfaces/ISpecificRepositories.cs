using OnlineStore.Domain.Entities;

namespace OnlineStore.DataAccess.Repositories.Interfaces;

public interface ICategoryRepository : IRepository<Category> { }

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
}

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetByCategoryAsync(int categoryId);
    Task<Product?> GetWithCategoryAsync(int id);
}

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetWithDetailsAsync(int id);         // includes Items + Products
    Task<List<Order>> GetByCustomerAsync(int customerId);
}

public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<OrderItem?> GetByOrderAndProductAsync(int orderId, int productId);
}
