namespace POS.Domain.ValueObjects;

public class Price
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "THB";
    
    public Price(decimal amount, string currency = "THB")
    {
        if (amount < 0)
            throw new ArgumentException("Price cannot be negative", nameof(amount));
        
        Amount = amount;
        Currency = currency;
    }
}
