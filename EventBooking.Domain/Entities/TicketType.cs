using EventBooking.Domain.Common;

namespace EventBooking.Domain.Entities
{
    public class TicketType : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty; // VIP, Regular, Early Bird, etc.
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }

        // for Concurrency control
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
