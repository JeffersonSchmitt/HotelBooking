using Application.Booking.DTO;
using Application.Booking.Responses;
using Domain.Booking.Ports;
using MediatR;

namespace Application.Booking.Queries
{
    public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, BookingResponse>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetBookingQueryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BookingResponse> Handle(GetBookingQuery request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetBooking(request.Id);
            var bookingDto = BookingDTO.MapToDto(booking);

            if (booking == null)
            {
                return new BookingResponse
                {
                    Success = false,
                    ErrorCode = Response.ErrorCodes.NOT_FOUND,
                    Message = "Guest not found"
                };
            }

            return new BookingResponse
            { 
                Success = true,
                Data = bookingDto
            };
        }
    }
}
