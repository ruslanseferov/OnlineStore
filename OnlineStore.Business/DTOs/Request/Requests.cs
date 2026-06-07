using OnlineStore.Domain.Enums;

namespace OnlineStore.Business.DTOs.Request;

// ── Category ──────────────────────────────────────────────────────────────────
public record CategoryRequest(string Name, string? Description);

// ── Product ───────────────────────────────────────────────────────────────────
public record ProductRequest(
    string Name,
    decimal Price,
    int Stock,
    decimal DiscountPercent,
    int CategoryId);

// ── Customer ──────────────────────────────────────────────────────────────────
public record CustomerRequest(string Name, string Email, string? Phone);

// ── Order ─────────────────────────────────────────────────────────────────────
public record CreateOrderRequest(int CustomerId);

public record AddOrderItemRequest(int ProductId, int Quantity);

public record ChangeOrderStatusRequest(OrderStatus NewStatus);
