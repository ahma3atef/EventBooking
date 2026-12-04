using EventBooking.Application.DTOs.Tickets;
using EventBooking.Application.Interfaces;
using EventBooking.Application.Interfaces.Services;
using EventBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Infrastructure.Services;

public class TicketTypeService : ITicketTypeService
{
    private readonly IUnitOfWork _unitOfWork;

    public TicketTypeService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<TicketTypeDto>> GetByEventId(int eventId)
    {
        var evExists = await _unitOfWork.Repository<Event, int>().Query()
            .AnyAsync(e => e.Id == eventId);

        if (!evExists)
            throw new KeyNotFoundException($"Event with ID {eventId} not found.");

        return await _unitOfWork.Repository<TicketType, int>().Query()
            .AsNoTracking()
            .Where(t => t.EventId == eventId)
            .OrderBy(t => t.Price)
            .Select(t => new TicketTypeDto
            {
                Id = t.Id,
                EventId = t.EventId,
                Name = t.Name,
                Price = t.Price,
                TotalQuantity = t.TotalQuantity,
                AvailableQuantity = t.AvailableQuantity
            })
            .ToListAsync();
    }

    public async Task<TicketTypeDto> Create(int eventId, CreateTicketTypeDto dto, string currentUserId, bool isAdmin)
    {
        var ev = await _unitOfWork.Repository<Event, int>().GetById(eventId)
            ?? throw new KeyNotFoundException($"Event with ID {eventId} not found.");

        if (!isAdmin && ev.OrganizerId != currentUserId)
            throw new UnauthorizedAccessException("You do not have permission to add tickets to this event.");

        var ticketType = new TicketType
        {
            EventId = eventId,
            Name = dto.Name.Trim(),
            Price = dto.Price,
            TotalQuantity = dto.Quantity,
            AvailableQuantity = dto.Quantity
        };

        await _unitOfWork.Repository<TicketType, int>().Add(ticketType);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(ticketType);
    }

    public async Task<TicketTypeDto> Update(int id, UpdateTicketTypeDto dto, string currentUserId, bool isAdmin)
    {
        var ticketType = await _unitOfWork.Repository<TicketType, int>().Query()
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new KeyNotFoundException($"TicketType with ID {id} not found.");

        if (!isAdmin && ticketType.Event.OrganizerId != currentUserId)
            throw new UnauthorizedAccessException("You do not have permission to update this ticket type.");

        var soldOrReservedCount = ticketType.TotalQuantity - ticketType.AvailableQuantity;
        if (dto.TotalQuantity < soldOrReservedCount)
            throw new InvalidOperationException(
                $"TotalQuantity cannot be less than already booked/reserved tickets ({soldOrReservedCount}).");

        ticketType.Name = dto.Name.Trim();
        ticketType.Price = dto.Price;
        ticketType.TotalQuantity = dto.TotalQuantity;
        ticketType.AvailableQuantity = dto.TotalQuantity - soldOrReservedCount;

        _unitOfWork.Repository<TicketType, int>().Update(ticketType);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(ticketType);
    }

    public async Task Delete(int id, string currentUserId, bool isAdmin)
    {
        var ticketType = await _unitOfWork.Repository<TicketType, int>().Query()
            .Include(t => t.Event)
            .Include(t => t.Tickets)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new KeyNotFoundException($"TicketType with ID {id} not found.");

        if (!isAdmin && ticketType.Event.OrganizerId != currentUserId)
            throw new UnauthorizedAccessException("You do not have permission to delete this ticket type.");

        var hasActiveOrBookedTickets = ticketType.Tickets.Any() ||
            ticketType.AvailableQuantity < ticketType.TotalQuantity;

        if (hasActiveOrBookedTickets)
            throw new InvalidOperationException("Cannot delete a ticket type that has bookings or reserved tickets.");

        ticketType.IsDeleted = true;
        _unitOfWork.Repository<TicketType, int>().Update(ticketType);
        await _unitOfWork.SaveChangesAsync();
    }

    private static TicketTypeDto MapToDto(TicketType t) => new()
    {
        Id = t.Id,
        EventId = t.EventId,
        Name = t.Name,
        Price = t.Price,
        TotalQuantity = t.TotalQuantity,
        AvailableQuantity = t.AvailableQuantity
    };
}