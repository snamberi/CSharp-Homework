public interface IPayment
{
    double Amount { get; set; }

    void ProcessPayment();
    void RefundPayment();
}
