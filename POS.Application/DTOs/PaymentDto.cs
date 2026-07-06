namespace POS.Application.DTOs;

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string Method { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Change { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? CardLast4Digits { get; set; }
    public string? ApprovalCode { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreatePaymentDto
{
    public Guid OrderId { get; set; }
    public string Method { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Change { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? CardLast4Digits { get; set; }
    public string? ApprovalCode { get; set; }
}
