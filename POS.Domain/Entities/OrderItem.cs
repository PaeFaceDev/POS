using POS.Domain.ValueObjects;

namespace POS.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public Money UnitPrice { get; set; } = null!;
    public Money TotalPrice { get; set; } = null!;
    
    public Order Order { get; set; } = null!;
}
