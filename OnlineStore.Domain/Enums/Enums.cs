namespace OnlineStore.Domain.Enums;

public enum ProductStatus
{
    Active,
    OutOfStock,
    Inactive
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}
