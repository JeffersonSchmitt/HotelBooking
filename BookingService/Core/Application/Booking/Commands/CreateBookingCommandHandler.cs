using Application.Booking.DTO;
using Application.Booking.Ports;
using Application.Booking.Requests;
using Application.Booking.Responses;
using Application.Payment.Responses;
using Domain.Booking.Exceptions;
using Domain.Booking.Ports;
using Domain.Guest.Ports;
using Domain.Room.Ports;
using Domain.Shared.Exceptions;
using MediatR;

namespace Application.Booking.Commands
{
    public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingResponse>, IBookingManager
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IRoomRepository _roomRepository;

        public CreateBookingCommandHandler(IBookingRepository bookingRepository,
            IGuestRepository guestRepository,
            IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _guestRepository = guestRepository;
            _roomRepository = roomRepository;
        }

        public async Task<BookingResponse> CreateBooking(CreateBookingRequest request)
        {
            try
            {
                var booking = BookingDTO.MapToEntity(request.Data);
                booking.Guest = await _guestRepository.Get(request.Data.GuestId);
                booking.Room = await _roomRepository.GetRoom(request.Data.RoomId);

                await booking.Save(_bookingRepository);
                request.Data.Id = booking.Id;

                return new BookingResponse
                {
                    Data = request.Data,
                    Success = true
                };
            }
            catch (MissingRequiredInformationException)
            {
                return new BookingResponse
                {
                    Success = false,
                    ErrorCode = Response.ErrorCodes.MISSING_REQUIRED_INFORMATION,
                    Message = "Missing required information"
                };

            }
            catch (RoomCannotBeBookedException)
            {
                return new BookingResponse
                {
                    Success = false,
                    ErrorCode = Response.ErrorCodes.MISSING_REQUIRED_INFORMATION,
                    Message = "Não pode ser reservado"
                };

            }

        }

        public Task<BookingResponse> GetBooking(int id)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentResponse> PayForBooking(PaymentRequestDto paymentRequestDto)
        {
            throw new NotImplementedException();
        }

        public async Task<BookingResponse> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            var createBookingRequest = new CreateBookingRequest
            {
                Data = request.BookingDTO
            };

            return await CreateBooking(createBookingRequest);
        }
    }
}
