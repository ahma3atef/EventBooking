using EventBooking.Application.DTOs.Tickets;
using EventBooking.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application.DTOs.Events
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class EventQueryParameters
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
    public class EventSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public EventStatus Status { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string OrganizerId { get; set; } = string.Empty;
        public string OrganizerName { get; set; } = string.Empty;
        public decimal? MinTicketPrice { get; set; }
        public int TotalAvailableTickets { get; set; }
    }
    public class EventDetailsDto : EventSummaryDto
    {
        public List<TicketTypeDto> TicketTypes { get; set; } = new();
    }

    public class CreateEventDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required, MaxLength(200)]
        public string VenueName { get; set; } = string.Empty;
        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public bool PublishImmediately { get; set; } = false;
    }
    public class UpdateEventDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required, MaxLength(200)]
        public string VenueName { get; set; } = string.Empty;
        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public EventStatus? Status { get; set; }
    }

}
