using EventBooking.Domain.Common;
using EventBooking.Domain.Enums;

namespace EventBooking.Domain.Entities
{
    public class Event : BaseEntity<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public EventStatus Status { get; set; } = EventStatus.Draft;
        
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public string OrganizerId { get; set; } = string.Empty;
        public ApplicationUser Organizer { get; set; } = null!;
        
        public ICollection<TicketType> TicketTypes { get; set; } = new List<TicketType>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
