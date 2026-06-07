using Microsoft.AspNetCore.Mvc;
using OnlineStore.Business.DTOs.Request;
using OnlineStore.Business.Services.Interfaces;

namespace OnlineStore.API.Controllers;

// ── Categories ────────────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _svc;
    public CategoriesController(ICategoryService svc) => _svc = svc;

    [HttpGet]          public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]  public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost]         public async Task<IActionResult> Create(CategoryRequest req) => Created("", await _svc.CreateAsync(req));
    [HttpPut("{id}")]  public async Task<IActionResult> Update(int id, CategoryRequest req) => Ok(await _svc.UpdateAsync(id, req));
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.DeleteAsync(id); return NoContent(); }
}

// ── Products ──────────────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc) => _svc = svc;

    [HttpGet]          public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]  public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost]         public async Task<IActionResult> Create(ProductRequest req) => Created("", await _svc.CreateAsync(req));
    [HttpPut("{id}")]  public async Task<IActionResult> Update(int id, ProductRequest req) => Ok(await _svc.UpdateAsync(id, req));
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.DeleteAsync(id); return NoContent(); }
}

// ── Customers ─────────────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _svc;
    public CustomersController(ICustomerService svc) => _svc = svc;

    [HttpGet]          public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]  public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost]         public async Task<IActionResult> Create(CustomerRequest req) => Created("", await _svc.CreateAsync(req));
    [HttpPut("{id}")]  public async Task<IActionResult> Update(int id, CustomerRequest req) => Ok(await _svc.UpdateAsync(id, req));
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.DeleteAsync(id); return NoContent(); }
}

// ── Orders ────────────────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _svc;
    public OrdersController(IOrderService svc) => _svc = svc;

    [HttpGet]          public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]  public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost]         public async Task<IActionResult> Create(CreateOrderRequest req) => Created("", await _svc.CreateAsync(req));
    [HttpPut("{id}")]  public async Task<IActionResult> Update(int id, CreateOrderRequest req) => Ok(await _svc.UpdateAsync(id, req));
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.DeleteAsync(id); return NoContent(); }

    // Extra order endpoints
    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddItem(int id, AddOrderItemRequest req) =>
        Ok(await _svc.AddItemAsync(id, req));

    [HttpDelete("{id}/items/{productId}")]
    public async Task<IActionResult> RemoveItem(int id, int productId) =>
        Ok(await _svc.RemoveItemAsync(id, productId));

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeOrderStatusRequest req) =>
        Ok(await _svc.ChangeStatusAsync(id, req));
}
