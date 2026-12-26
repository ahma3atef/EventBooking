using EventBooking.Domain.Enums;

namespace EventBooking.Application.DTOs.Bookings
{
    public class CreateBookingDto
    {
        public int EventId { get; set; }
        public List<CreateTicketDto> Tickets { get; set; } = new();
    }

    public class CreateTicketDto
    {
        public int TicketTypeId { get; set; }
        public int Quantity { get; set; }
    }

    public class BookingDto
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public int TotalAmount { get; set; }
        public BookingStatus Status { get; set; }
        public string? PaymentReference { get; set; }
        public string UserId { get; set; }
        public int EventId { get; set; }
        public List<TicketBookingDto> Tickets { get; set; } = new();
    }

    public class TicketBookingDto
    {
        public int Id { get; set; }
        public int TicketTypeId { get; set; }
        public string TicketTypeName { get; set; } 
        public int Price { get; set; }
        public string TicketNumber { get; set; }
        public DateTime IssuedAt { get; set; }
    }

    public class UpdateBookingStatusDto
    {
        public string PaymentReference { get; set; }
    }
}
