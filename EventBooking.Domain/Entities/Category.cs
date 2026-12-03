using EventBooking.Domain.Common;

namespace EventBooking.Domain.Entities
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
