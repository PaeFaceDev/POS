namespace POS.Domain.Entities;

public class Promotion : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PromotionType Type { get; set; }
    public decimal DiscountValue { get; set; } // Percentage or fixed amount
    public decimal MinimumPurchase { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int? MaxUses { get; set; }
    public int CurrentUses { get; set; } = 0;
    public string? ApplicableCategories { get; set; } // JSON array of category IDs
    public string? ApplicableProducts { get; set; } // JSON array of product IDs
    
    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

public enum PromotionType
{
    Percentage,
    FixedAmount,
    BuyXGetY,
    Bundle
}
