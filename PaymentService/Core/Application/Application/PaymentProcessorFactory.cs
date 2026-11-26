using Application.Booking.DTO;
using Application.Payment.Ports;
using Payment.Application.MercadoPago;
using System.Linq.Expressions;

namespace Payment.Application
{
    public class PaymentProcessorFactory : IPaymentProcessorFactory
    {
        public IPaymentProcessor GetPaymentProcessor(SupportedPaymentProviders selectedPaymentProvider)
        {
            switch (selectedPaymentProvider)
            {
                case SupportedPaymentProviders.MercadoPago:
                    return new MercadoPagoAdapter();
                default:
                    return new NotImplementedPaymentProvider();
            }
        }
    }
}
