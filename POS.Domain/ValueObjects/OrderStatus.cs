namespace POS.Domain.ValueObjects;

public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled,
    Refunded
}
