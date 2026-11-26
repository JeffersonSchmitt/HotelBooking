namespace Application.Booking.DTO
{
    public enum SupportedPaymentProviders
    {
        Paypal,
        Stripe,
        PagSeguro,
        MercadoPago
    }
    public enum SupportedPaymentMethods
    {
        DebitCard,
        CreditCard,
        BankTransfer,
        Pix,
        Boleto
    }
    public class PaymentRequestDto
    {
        public int BookingId { get; set; }
        public string PaymentIntention { get; set; } = string.Empty;
        public SupportedPaymentProviders PaymentProvider { get; set; }
        public SupportedPaymentMethods PaymentMethod { get; set; }
    }
}
