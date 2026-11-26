using Application.Booking.DTO;
using Application.Booking.Requests;
using Application.Booking.Responses;
using Application.Payment.Responses;

namespace Application.Booking.Ports
{
    public interface IBookingManager
    {
        Task<BookingResponse> CreateBooking(CreateBookingRequest request);
        Task<BookingResponse> GetBooking(int id);
        Task<PaymentResponse> PayForBooking(PaymentRequestDto paymentRequestDto);
    }
}
