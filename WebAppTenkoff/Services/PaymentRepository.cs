using System.Collections.Concurrent;

public class PaymentRepository
{
    private readonly ConcurrentDictionary<string, PaymentStatus> _payments = new();

    public void AddPayment(PaymentStatus payment)
    {
        _payments[payment.PaymentId] = payment;
    }

    public bool TryGetPayment(string paymentId, out PaymentStatus? payment)
    {
        return _payments.TryGetValue(paymentId, out payment);
    }

    public void UpdatePaymentStatus(string paymentId, string status, DateTime? paidAt = null)
    {
        if (_payments.TryGetValue(paymentId, out var payment))
        {
            payment.Status = status;
            payment.PaidAt = paidAt;
        }
    }

    public void RemovePayment(string paymentId)
    {
        _payments.TryRemove(paymentId, out _);
    }
}