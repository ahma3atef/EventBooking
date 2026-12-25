using EventBooking.Application.Common;
using EventBooking.Application.DTOs.Bookings;
using EventBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ICurrentUserService _currentUser;

        public BookingsController(IBookingService bookingService, ICurrentUserService currentUser)
        {
            _bookingService = bookingService;
            _currentUser = currentUser;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
        {
            var booking = await _bookingService.CreateBooking(dto, _currentUser.UserId!);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id },
                ApiResponse<BookingDto>.Ok(booking, "Booking created successfully. Please complete payment within 30 minutes."));
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var isAdmin = _currentUser.Role == AppRoles.Admin;
            var booking = await _bookingService.GetById(id, _currentUser.UserId!, isAdmin);
            return Ok(ApiResponse<BookingDto>.Ok(booking));
        }

        [Authorize]
        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var bookings = await _bookingService.GetUserBookings(_currentUser.UserId!);
            return Ok(ApiResponse<IReadOnlyList<BookingDto>>.Ok(bookings));
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("event/{eventId:int}")]
        public async Task<IActionResult> GetEventBookings(int eventId)
        {
            var bookings = await _bookingService.GetEventBookings(eventId);
            return Ok(ApiResponse<IReadOnlyList<BookingDto>>.Ok(bookings));
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingService.GetAll();
            return Ok(ApiResponse<IReadOnlyList<BookingDto>>.Ok(bookings));
        }

        [Authorize]
        [HttpPut("{id:int}/confirm")]
        public async Task<IActionResult> ConfirmBooking(int id, [FromBody] UpdateBookingStatusDto dto)
        {
            var isAdmin = _currentUser.Role == AppRoles.Admin;
            var booking = await _bookingService.ConfirmBooking(id, dto.PaymentReference, _currentUser.UserId!, isAdmin);
            return Ok(ApiResponse<BookingDto>.Ok(booking, "Booking confirmed successfully!"));
        }

        [Authorize]
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var isAdmin = _currentUser.Role == AppRoles.Admin;
            var booking = await _bookingService.CancelBooking(id, _currentUser.UserId!, isAdmin);
            return Ok(ApiResponse<BookingDto>.Ok(booking, "Booking cancelled successfully."));
        }
    }
}
