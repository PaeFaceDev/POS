using POS.Domain.ValueObjects;

namespace POS.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Price Price { get; set; } = null!;
    public int StockQuantity { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? ImageUrl { get; set; }
    public int LowStockThreshold { get; set; } = 10;
    public bool IsActive { get; set; } = true;
    public Guid? CategoryId { get; set; }
    
    // Navigation
    public virtual Category? Category { get; set; }
}
