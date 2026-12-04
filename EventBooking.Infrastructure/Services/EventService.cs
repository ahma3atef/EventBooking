using EventBooking.Application.DTOs.Events;
using EventBooking.Application.Helper;
using EventBooking.Application.Interfaces;
using EventBooking.Application.Interfaces.Services;
using EventBooking.Domain.Entities;
using EventBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        public EventService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<EventSummaryDto>> GetPublicEvents(EventQueryParameters parameters)
        {
            var pageNumber = parameters.PageNumber < 1 ? 1 : parameters.PageNumber;
            var pageSize = parameters.PageSize is < 1 or > 50 ? 10 : parameters.PageSize;

            var query = _unitOfWork.Repository<Event, int>().Query()
                .AsNoTracking()
                .Include(e => e.Organizer)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Where(e => e.Status == EventStatus.Published);

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim().ToLower();
                query = query.Where(e =>
                    e.Title.ToLower().Contains(search) ||
                    e.Description.ToLower().Contains(search) ||
                    e.VenueName.ToLower().Contains(search) ||
                    e.Address.ToLower().Contains(search));
            }

            if (parameters.CategoryId.HasValue)
                query = query.Where(e => e.CategoryId == parameters.CategoryId.Value);

            if (parameters.FromDate.HasValue)
                query = query.Where(e => e.StartDate >= parameters.FromDate.Value);

            if (parameters.ToDate.HasValue)
                query = query.Where(e => e.StartDate <= parameters.ToDate.Value);

            if (parameters.MaxPrice.HasValue)
                query = query.Where(e => e.TicketTypes.Any(t => t.Price <= parameters.MaxPrice.Value));

            query = parameters.SortBy?.ToLower() switch
            {
                "price_asc" => query.OrderBy(e => e.TicketTypes.Min(t => (decimal?)t.Price) ?? decimal.MaxValue),
                "price_desc" => query.OrderByDescending(e => e.TicketTypes.Min(t => (decimal?)t.Price) ?? 0),
                "newest" => query.OrderByDescending(e => e.CreatedAt),
                _ => query.OrderBy(e => e.StartDate)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => Mapping.MapToSummaryDto(e))
                .ToListAsync();

            return new PagedResult<EventSummaryDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<EventDetailsDto> GetById(int eventId)
        {
            var ev = await _unitOfWork.Repository<Event, int>().Query()
                .AsNoTracking()
                .Include(e => e.Organizer)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .FirstOrDefaultAsync(e => e.Id == eventId);
         
            if (ev == null)
                throw new KeyNotFoundException($"Event with ID {eventId} not found.");
            return Mapping.MapToDetailsDto(ev);
        }

        public async Task<IReadOnlyList<EventSummaryDto>> GetOrganizerEvents(string organizerId)
        {
            return await _unitOfWork.Repository<Event, int>().Query()
                .AsNoTracking()
                .Include(e => e.Organizer)
                .Include(e => e.Category)
                .Include(e => e.TicketTypes)
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => Mapping.MapToSummaryDto(e))
                .ToListAsync();
        }

        public async Task<EventDetailsDto> CreateEvent(CreateEventDto createEventDto, string organizerId)
        {
            Mapping.ValidateDates(createEventDto.StartDate, createEventDto.EndDate);

            var categoryExists = await _unitOfWork.Repository<Category, int>().Query()
                .AnyAsync(c => c.Id == createEventDto.CategoryId);

            if (!categoryExists)
                throw new KeyNotFoundException($"Category with ID {createEventDto.CategoryId} not found.");

            var newEvent = new Event
            {
                Title = createEventDto.Title,
                Description = createEventDto.Description,
                StartDate = createEventDto.StartDate,
                EndDate = createEventDto.EndDate,
                VenueName = createEventDto.VenueName,
                Address = createEventDto.Address,
                ImageUrl = createEventDto?.ImageUrl,
                CategoryId = createEventDto.CategoryId,
                OrganizerId = organizerId,
                Status = createEventDto.PublishImmediately ? EventStatus.Published : EventStatus.Draft,
            };
           
            await _unitOfWork.Repository<Event, int>().Add(newEvent);
            await _unitOfWork.SaveChangesAsync();
            
            return await GetById(newEvent.Id);
        }

        public async Task<EventDetailsDto> UpdateEvent(int id, UpdateEventDto dto, string currentUserId, bool isAdmin)
        {
            Mapping.ValidateDates(dto.StartDate, dto.EndDate);

            var ev = await _unitOfWork.Repository<Event, int>().Query()
                .FirstOrDefaultAsync(e => e.Id == id)
                ?? throw new KeyNotFoundException($"Event with ID {id} not found.");

            Mapping.EnsureOwnerOrAdmin(ev.OrganizerId, currentUserId, isAdmin);

            var categoryExists = await _unitOfWork.Repository<Category, int>().Query()
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                throw new KeyNotFoundException($"Category with ID {dto.CategoryId} not found.");

            ev.Title = dto.Title.Trim();
            ev.Description = dto.Description.Trim();
            ev.StartDate = dto.StartDate;
            ev.EndDate = dto.EndDate;
            ev.VenueName = dto.VenueName.Trim();
            ev.Address = dto.Address.Trim();
            ev.ImageUrl = dto.ImageUrl?.Trim();
            ev.CategoryId = dto.CategoryId;

            if (dto.Status.HasValue)
                ev.Status = dto.Status.Value;

            _unitOfWork.Repository<Event, int>().Update(ev);
            await _unitOfWork.SaveChangesAsync();

            return await GetById(ev.Id);
        }

        public async Task Delete(int id, string currentUserId, bool isAdmin)
        {
            var ev = await _unitOfWork.Repository<Event, int>().Query()
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.Id == id)
                ?? throw new KeyNotFoundException($"Event with ID {id} not found.");

            Mapping.EnsureOwnerOrAdmin(ev.OrganizerId, currentUserId, isAdmin);

            if (ev.Bookings.Any())
                throw new InvalidOperationException("Cannot delete an event that already has bookings. Cancel it instead.");

            ev.IsDeleted = true;
            _unitOfWork.Repository<Event, int>().Update(ev);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
