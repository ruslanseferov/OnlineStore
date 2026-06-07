using Microsoft.EntityFrameworkCore;
using OnlineStore.DataAccess.Context;
using OnlineStore.DataAccess.Repositories.Interfaces;
using OnlineStore.Domain.Entities;

namespace OnlineStore.DataAccess.Repositories.Implementations;

// ── Category ────────────────────────────────────────────────────────────────
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext db) : base(db) { }
}

// ── Customer ─────────────────────────────────────────────────────────────────
public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext db) : base(db) { }

    public async Task<Customer?> GetByEmailAsync(string email) =>
        await _set.FirstOrDefaultAsync(c => c.Email == email);
}

// ── Product ──────────────────────────────────────────────────────────────────
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext db) : base(db) { }

    public async Task<List<Product>> GetByCategoryAsync(int categoryId) =>
        await _set.Where(p => p.CategoryId == categoryId).ToListAsync();

    public async Task<Product?> GetWithCategoryAsync(int id) =>
        await _set.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
}

// ── Order ────────────────────────────────────────────────────────────────────
public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext db) : base(db) { }

    public async Task<Order?> GetWithDetailsAsync(int id) =>
        await _set
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<Order>> GetByCustomerAsync(int customerId) =>
        await _set
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Items)
            .ToListAsync();
}

// ── OrderItem ─────────────────────────────────────────────────────────────────
public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext db) : base(db) { }

    public async Task<OrderItem?> GetByOrderAndProductAsync(int orderId, int productId) =>
        await _set.FirstOrDefaultAsync(i => i.OrderId == orderId && i.ProductId == productId);
}
