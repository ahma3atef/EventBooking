using EventBooking.Application.DTOs.Bookings;

namespace EventBooking.Application.Interfaces.Services
{
    public interface IBookingService
    {
        Task<BookingDto> CreateBooking(CreateBookingDto dto, string userId);
        Task<BookingDto> GetById(int bookingId, string userId, bool isAdmin = false);
        Task<IReadOnlyList<BookingDto>> GetUserBookings(string userId);
        Task<IReadOnlyList<BookingDto>> GetEventBookings(int eventId);
        Task<BookingDto> ConfirmBooking(int bookingId, string paymentReference, string userId, bool isAdmin = false);
        Task<BookingDto> CancelBooking(int bookingId, string userId, bool isAdmin = false);
        Task<IReadOnlyList<BookingDto>> GetAll();
    }
}
