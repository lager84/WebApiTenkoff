public class PaymentConfig
{
    public PriceRange PriceRange { get; set; } = new();
    public List<string> Addresses { get; set; } = new();
}

public class PriceRange
{
    public decimal Min { get; set; }
    public decimal Max { get; set; }
}