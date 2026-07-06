namespace POS.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public decimal Change { get; set; }
    public string? ReferenceNumber { get; set; } // For card transactions
    public string? CardLast4Digits { get; set; }
    public string? ApprovalCode { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Completed;
    
    // Navigation
    public virtual Order Order { get; set; } = null!;
}

public enum PaymentMethod
{
    Cash,
    CreditCard,
    DebitCard,
    QRCode,
    MobileBanking,
    GiftCard,
    StoreCredit
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}
