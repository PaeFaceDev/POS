namespace POS.Domain.Entities;

public class Shift : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public decimal OpeningCash { get; set; }
    public decimal ClosingCash { get; set; }
    public decimal CashDifference { get; set; }
    public string? Notes { get; set; }
    public ShiftStatus Status { get; set; } = ShiftStatus.Open;
    
    // Navigation
    public virtual Employee Employee { get; set; } = null!;
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

public enum ShiftStatus
{
    Open,
    Closed
}
