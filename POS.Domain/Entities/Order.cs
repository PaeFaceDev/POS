using POS.Domain.ValueObjects;

namespace POS.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public Money Subtotal { get; set; } = null!;
    public Money TaxAmount { get; set; } = null!;
    public Money DiscountAmount { get; set; } = null!;
    public Money TotalAmount { get; set; } = null!;
    public decimal TaxRate { get; set; } = 0.07m; // 7% VAT default
    public Guid? CustomerId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? ShiftId { get; set; }
    public Guid? PromotionId { get; set; }
    public string? Notes { get; set; }
    public string? CustomerName { get; set; }
    
    // Navigation
    public virtual Customer? Customer { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual Shift? Shift { get; set; }
    public virtual Promotion? Promotion { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
