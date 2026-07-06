namespace POS.Application.DTOs;

public class ShiftDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public decimal OpeningCash { get; set; }
    public decimal ClosingCash { get; set; }
    public decimal CashDifference { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class OpenShiftDto
{
    public Guid EmployeeId { get; set; }
    public decimal OpeningCash { get; set; }
}

public class CloseShiftDto
{
    public decimal ClosingCash { get; set; }
    public string? Notes { get; set; }
}
