using Application.Booking.Commands;
using Application.Booking.DTO;
using Application.Booking.Ports;
using Application.Booking.Queries;
using Application.Booking.Requests;
using Application.Payment.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingManager _bookingManager;
        private readonly ILogger<BookingController> _logger;
        private readonly IMediator _mediator;

        public BookingController(IBookingManager bookingManager, ILogger<BookingController> logger, IMediator mediator)
        {
            _bookingManager = bookingManager;
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost(Name = "CreateBooking")]
        public async Task<ActionResult<BookingDTO>> Post(BookingDTO booking)
        {
            var command = new CreateBookingCommand
            {
                BookingDTO = booking
            };
            var result = await _mediator.Send(command);

            if (result.Success) return Created("Hospede cadastrado com sucesso", result.Data);

            if (result.ErrorCode == Application.Response.ErrorCodes.MISSING_REQUIRED_INFORMATION)
            {
                return BadRequest(result);
            }
            _logger.LogError("Error creating guest: {ErrorCode}", result.ErrorCode);
            return BadRequest(500);
        }

        [HttpGet("{id}", Name = "GetBooking")]
        public async Task<ActionResult<BookingDTO>> Get(int id)
        {

            var query = new GetBookingQuery
            {
                Id = id
            };

            var result = await _mediator.Send(query);

            if (result.Success) return Ok(result.Data);

            if (result.ErrorCode == Application.Response.ErrorCodes.NOT_FOUND)
            {
                return NotFound(result);
            }

            _logger.LogError("Error getting guest: {ErrorCode}", result.ErrorCode);
            return BadRequest(500);
        }

        [HttpPost]
        [Route("{bookingId}/pay")]
        public async Task<ActionResult<PaymentResponse>> Pay(PaymentRequestDto paymentRequestDto, int bookingId)
        {
            paymentRequestDto.BookingId = bookingId;
            var result = await _bookingManager.PayForBooking(paymentRequestDto);
            if (result.Success) return Ok(result.Data);
            if (result.ErrorCode == Application.Response.ErrorCodes.NOT_FOUND)
            {
                return NotFound(result);
            }
            _logger.LogError("Error paying booking: {ErrorCode}", result.ErrorCode);
            return BadRequest(500);
        }
    }
}
