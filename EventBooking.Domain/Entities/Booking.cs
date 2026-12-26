using EventBooking.Domain.Common;
using EventBooking.Domain.Enums;

namespace EventBooking.Domain.Entities
{
    public class Booking : BaseEntity<int>
    {
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
        public int TotalAmount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string? PaymentReference { get; set; }

        // Payment Gateway fields
        public string? PaymentIntentId { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime? PaymentConfirmedAt { get; set; }
        public string? PaymentMethodId { get; set; }
        public string? FailureReason { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
