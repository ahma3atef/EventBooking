using EventBooking.Domain.Common;

namespace EventBooking.Domain.Entities
{
    public class Ticket : BaseEntity<int>
    {
        public string AttendeeName { get; set; } = string.Empty;
        public string TicketCode { get; set; } = Guid.NewGuid().ToString("N").ToUpper(); // Unique ticket code
        public decimal PriceAtBooking { get; set; }
        public bool IsCheckedIn { get; set; } = false;
        public DateTime? CheckedInAt { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;

        public int TicketTypeId { get; set; }
        public TicketType TicketType { get; set; } = null!;
    }
}
