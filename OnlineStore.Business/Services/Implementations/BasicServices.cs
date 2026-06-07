using OnlineStore.Business.DTOs.Request;
using OnlineStore.Business.DTOs.Response;
using OnlineStore.Business.Exceptions;
using OnlineStore.Business.Services.Interfaces;
using OnlineStore.DataAccess.Repositories.Interfaces;
using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Enums;

namespace OnlineStore.Business.Services.Implementations;

// ── Category ──────────────────────────────────────────────────────────────────
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public async Task<List<CategoryResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(Map).ToList();

    public async Task<CategoryResponse> GetByIdAsync(int id) =>
        Map(await FindOrThrow(id));

    public async Task<CategoryResponse> CreateAsync(CategoryRequest req)
    {
        var entity = new Category { Name = req.Name, Description = req.Description };
        return Map(await _repo.CreateAsync(entity));
    }

    public async Task<CategoryResponse> UpdateAsync(int id, CategoryRequest req)
    {
        var entity = await FindOrThrow(id);
        entity.Name = req.Name;
        entity.Description = req.Description;
        return Map(await _repo.UpdateAsync(entity));
    }

    public async Task DeleteAsync(int id) =>
        await _repo.DeleteAsync(await FindOrThrow(id));

    private async Task<Category> FindOrThrow(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new NotFoundException($"Category {id} not found.");

    private static CategoryResponse Map(Category c) =>
        new(c.Id, c.Name, c.Description);
}

// ── Product ───────────────────────────────────────────────────────────────────
public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<List<ProductResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(p => Map(p, null)).ToList();

    public async Task<ProductResponse> GetByIdAsync(int id)
    {
        var p = await _repo.GetWithCategoryAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");
        return Map(p, p.Category.Name);
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest req)
    {
        ValidateDiscount(req.DiscountPercent);
        var entity = new Product
        {
            Name = req.Name, Price = req.Price,
            Stock = req.Stock, DiscountPercent = req.DiscountPercent,
            CategoryId = req.CategoryId,
            Status = req.Stock > 0 ? ProductStatus.Active : ProductStatus.OutOfStock
        };
        return Map(await _repo.CreateAsync(entity), null);
    }

    public async Task<ProductResponse> UpdateAsync(int id, ProductRequest req)
    {
        ValidateDiscount(req.DiscountPercent);
        var entity = await FindOrThrow(id);
        entity.Name = req.Name;
        entity.Price = req.Price;
        entity.Stock = req.Stock;
        entity.DiscountPercent = req.DiscountPercent;
        entity.CategoryId = req.CategoryId;
        // Re-evaluate status only if it was OutOfStock or Active
        if (entity.Status != ProductStatus.Inactive)
            entity.Status = req.Stock > 0 ? ProductStatus.Active : ProductStatus.OutOfStock;
        return Map(await _repo.UpdateAsync(entity), null);
    }

    public async Task DeleteAsync(int id) =>
        await _repo.DeleteAsync(await FindOrThrow(id));

    private async Task<Product> FindOrThrow(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new NotFoundException($"Product {id} not found.");

    private static void ValidateDiscount(decimal d)
    {
        if (d < 0 || d > 50)
            throw new BusinessRuleException("Discount must be between 0% and 50%.");
    }

    private static ProductResponse Map(Product p, string? categoryName) =>
        new(p.Id, p.Name, p.Price, p.Stock, p.DiscountPercent,
            p.FinalPrice, p.Status, p.CategoryId, categoryName ?? "");
}

// ── Customer ──────────────────────────────────────────────────────────────────
public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    public CustomerService(ICustomerRepository repo) => _repo = repo;

    public async Task<List<CustomerResponse>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(Map).ToList();

    public async Task<CustomerResponse> GetByIdAsync(int id) =>
        Map(await FindOrThrow(id));

    public async Task<CustomerResponse> CreateAsync(CustomerRequest req)
    {
        var existing = await _repo.GetByEmailAsync(req.Email);
        if (existing is not null)
            throw new BusinessRuleException($"Email '{req.Email}' is already in use.");

        var entity = new Customer { Name = req.Name, Email = req.Email, Phone = req.Phone };
        return Map(await _repo.CreateAsync(entity));
    }

    public async Task<CustomerResponse> UpdateAsync(int id, CustomerRequest req)
    {
        var entity = await FindOrThrow(id);
        var conflict = await _repo.GetByEmailAsync(req.Email);
        if (conflict is not null && conflict.Id != id)
            throw new BusinessRuleException($"Email '{req.Email}' is already in use.");

        entity.Name = req.Name;
        entity.Email = req.Email;
        entity.Phone = req.Phone;
        return Map(await _repo.UpdateAsync(entity));
    }

    public async Task DeleteAsync(int id) =>
        await _repo.DeleteAsync(await FindOrThrow(id));

    private async Task<Customer> FindOrThrow(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new NotFoundException($"Customer {id} not found.");

    private static CustomerResponse Map(Customer c) =>
        new(c.Id, c.Name, c.Email, c.Phone);
}
