
using EventBooking.Application.DTOs.Events;

namespace EventBooking.Application.Interfaces.Services
{
    public interface IEventService
    {
        Task<PagedResult<EventSummaryDto>> GetPublicEvents(EventQueryParameters queryParameters);
        Task<EventDetailsDto> GetById(int eventId);
        Task<IReadOnlyList<EventSummaryDto>> GetOrganizerEvents(string organizerId);
        Task<EventDetailsDto> CreateEvent(CreateEventDto createEventDto, string organizerId);
        Task<EventDetailsDto> UpdateEvent(int eventId, UpdateEventDto updateEventDto, string currentUserId, bool isAdmin);
        Task Delete(int eventId, string currentUserId, bool isAdmin);
    }
}
