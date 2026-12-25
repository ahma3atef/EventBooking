using EventBooking.Application.DTOs.Bookings;
using EventBooking.Application.Interfaces;
using EventBooking.Application.Interfaces.Services;
using EventBooking.Domain.Entities;
using EventBooking.Domain.Enums;
using EventBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public BookingService(IUnitOfWork unitOfWork, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<BookingDto> CreateBooking(CreateBookingDto dto, string userId)
        {
            if (dto.Tickets.Count == 0)
                throw new InvalidOperationException("Booking must contain at least one ticket.");

            var eventEntity = await _context.Events.FindAsync(dto.EventId);
            if (eventEntity == null)
                throw new KeyNotFoundException($"Event with ID {dto.EventId} not found.");

            if (eventEntity.IsDeleted)
                throw new InvalidOperationException("Event is no longer available.");

            var booking = new Booking
            {
                UserId = userId,
                EventId = dto.EventId,
                BookingDate = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30),
                Status = BookingStatus.Pending,
                TotalAmount = 0,
                Tickets = new List<Ticket>()
            };

            foreach (var ticketDto in dto.Tickets)
            {
                var ticketType = await _context.TicketTypes.FindAsync(ticketDto.TicketTypeId);
                if (ticketType == null)
                    throw new KeyNotFoundException($"Ticket type with ID {ticketDto.TicketTypeId} not found.");

                if (ticketType.IsDeleted)
                    throw new InvalidOperationException($"Ticket type {ticketType.Name} is no longer available.");

                if (ticketType.AvailableQuantity < ticketDto.Quantity)
                    throw new InvalidOperationException($"Not enough tickets available for {ticketType.Name}.");

                for (int i = 0; i < ticketDto.Quantity; i++)
                {
                    var ticket = new Ticket
                    {
                        BookingId = booking.Id,
                        TicketTypeId = ticketDto.TicketTypeId,
                        PriceAtBooking = ticketType.Price,
                        AttendeeName = string.Empty,
                        IsCheckedIn = false
                    };
                    booking.Tickets.Add(ticket);
                    booking.TotalAmount += (int)ticketType.Price;
                }

                ticketType.AvailableQuantity -= ticketDto.Quantity;
            }

            await _context.Bookings.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            return await MapBookingToDto(booking);
        }

        public async Task<BookingDto> GetById(int bookingId, string userId, bool isAdmin = false)
        {
            var booking = await _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");

            if (!isAdmin && booking.UserId != userId)
                throw new UnauthorizedAccessException("You do not have permission to view this booking.");

            return await MapBookingToDto(booking);
        }

        public async Task<IReadOnlyList<BookingDto>> GetUserBookings(string userId)
        {
            var bookings = await _context.Bookings
                .Where(b => b.UserId == userId && !b.IsDeleted)
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .ToListAsync();

            var dtos = new List<BookingDto>();
            foreach (var booking in bookings)
            {
                dtos.Add(await MapBookingToDto(booking));
            }
            return dtos;
        }

        public async Task<IReadOnlyList<BookingDto>> GetEventBookings(int eventId)
        {
            var bookings = await _context.Bookings
                .Where(b => b.EventId == eventId && !b.IsDeleted)
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .ToListAsync();

            var dtos = new List<BookingDto>();
            foreach (var booking in bookings)
            {
                dtos.Add(await MapBookingToDto(booking));
            }
            return dtos;
        }

        public async Task<BookingDto> ConfirmBooking(int bookingId, string paymentReference, string userId, bool isAdmin = false)
        {
            var booking = await _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");

            if (!isAdmin && booking.UserId != userId)
                throw new UnauthorizedAccessException("You do not have permission to confirm this booking.");

            if (booking.Status != BookingStatus.Pending)
                throw new InvalidOperationException("Only pending bookings can be confirmed.");

            if (booking.ExpiresAt < DateTime.UtcNow)
                throw new InvalidOperationException("Booking has expired.");

            booking.Status = BookingStatus.Confirmed;
            booking.PaymentReference = paymentReference;
            booking.ExpiresAt = null;

            await _unitOfWork.SaveChangesAsync();

            return await MapBookingToDto(booking);
        }

        public async Task<BookingDto> CancelBooking(int bookingId, string userId, bool isAdmin = false)
        {
            var booking = await _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted);

            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");

            if (!isAdmin && booking.UserId != userId)
                throw new UnauthorizedAccessException("You do not have permission to cancel this booking.");

            if (booking.Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Booking is already cancelled.");

            booking.Status = BookingStatus.Cancelled;

            foreach (var ticket in booking.Tickets)
            {
                var ticketType = await _context.TicketTypes.FindAsync(ticket.TicketTypeId);
                if (ticketType != null)
                {
                    ticketType.AvailableQuantity += 1;
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return await MapBookingToDto(booking);
        }

        public async Task<IReadOnlyList<BookingDto>> GetAll()
        {
            var bookings = await _context.Bookings
                .Where(b => !b.IsDeleted)
                .Include(b => b.Tickets)
                .ThenInclude(t => t.TicketType)
                .ToListAsync();

            var dtos = new List<BookingDto>();
            foreach (var booking in bookings)
            {
                dtos.Add(await MapBookingToDto(booking));
            }
            return dtos;
        }

        private async Task<BookingDto> MapBookingToDto(Booking booking)
        {
            var dto = new BookingDto
            {
                Id = booking.Id,
                BookingDate = booking.BookingDate,
                ExpiresAt = booking.ExpiresAt,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                PaymentReference = booking.PaymentReference,
                UserId = booking.UserId,
                EventId = booking.EventId,
                Tickets = booking.Tickets.Select(t => new TicketBookingDto
                {
                    Id = t.Id,
                    TicketTypeId = t.TicketTypeId,
                    TicketTypeName = t.TicketType.Name,
                    Price = (int)t.PriceAtBooking,
                    TicketNumber = t.TicketCode,
                    IssuedAt = t.CreatedAt
                }).ToList()
            };
            return await Task.FromResult(dto);
        }
    }
}
