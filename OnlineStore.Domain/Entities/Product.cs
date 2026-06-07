using OnlineStore.Domain.Enums;

namespace OnlineStore.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // Must be between 0 and 50 — enforced in business layer
    public decimal DiscountPercent { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    /// <summary>Price after applying discount.</summary>
    public decimal FinalPrice => Price - Price * DiscountPercent / 100;
}
