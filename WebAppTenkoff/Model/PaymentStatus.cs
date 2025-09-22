public class PaymentStatus
{
    public string PaymentId { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "waiting"; // waiting, paid, expired
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}