using EventBooking.Application.DTOs.Events;
using EventBooking.Application.DTOs.Tickets;
using EventBooking.Domain.Entities;

namespace EventBooking.Application.Helper
{
    public static class Mapping
    {
        public static void ValidateDates(DateTime startDate, DateTime endDate)
        {
            if (endDate <= startDate)
                throw new ArgumentException("EndDate must be later than StartDate.");
        }

        public static void EnsureOwnerOrAdmin(string organizerId, string currentUserId, bool isAdmin)
        {
            if (!isAdmin && organizerId != currentUserId)
                throw new UnauthorizedAccessException("You do not have permission to modify this event.");
        }

        public static EventSummaryDto MapToSummaryDto(Event e) => new()
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            VenueName = e.VenueName,
            Address = e.Address,
            ImageUrl = e.ImageUrl,
            Status = e.Status,
            CategoryId = e.CategoryId,
            CategoryName = e.Category.Name,
            OrganizerId = e.OrganizerId,
            OrganizerName = e.Organizer.FullName,
            MinTicketPrice = e.TicketTypes.Any() ? e.TicketTypes.Min(t => t.Price) : null,
            TotalAvailableTickets = e.TicketTypes.Sum(t => t.AvailableQuantity)
        };

        public static EventDetailsDto MapToDetailsDto(Event e) => new()
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            VenueName = e.VenueName,
            Address = e.Address,
            ImageUrl = e.ImageUrl,
            Status = e.Status,
            CategoryId = e.CategoryId,
            CategoryName = e.Category.Name,
            OrganizerId = e.OrganizerId,
            OrganizerName = e.Organizer.FullName,
            MinTicketPrice = e.TicketTypes.Any() ? e.TicketTypes.Min(t => t.Price) : null,
            TotalAvailableTickets = e.TicketTypes.Sum(t => t.AvailableQuantity),
            TicketTypes = e.TicketTypes.Select(t => new TicketTypeDto
            {
                Id = t.Id,
                EventId = t.EventId,
                Name = t.Name,
                Price = t.Price,
                TotalQuantity = t.TotalQuantity,
                AvailableQuantity = t.AvailableQuantity
            }).ToList()
        };
    }
}