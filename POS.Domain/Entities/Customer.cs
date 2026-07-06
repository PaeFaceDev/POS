namespace POS.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxId { get; set; } // For tax invoices
    public int LoyaltyPoints { get; set; } = 0;
    public decimal TotalSpent { get; set; } = 0;
    
    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
