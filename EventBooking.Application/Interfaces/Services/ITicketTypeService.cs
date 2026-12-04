using EventBooking.Application.DTOs.Tickets;

namespace EventBooking.Application.Interfaces.Services
{
    public interface ITicketTypeService
    {
        Task<IReadOnlyList<TicketTypeDto>> GetByEventId(int eventId);
        Task<TicketTypeDto> Create(int eventId, CreateTicketTypeDto dto, string currentUserId, bool isAdmin);
        Task<TicketTypeDto> Update(int id, UpdateTicketTypeDto dto, string currentUserId, bool isAdmin);
        Task Delete(int id, string currentUserId, bool isAdmin);
    }
}