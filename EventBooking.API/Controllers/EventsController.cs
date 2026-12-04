using EventBooking.Application.Common;
using EventBooking.Application.DTOs.Events;
using EventBooking.Application.DTOs.Tickets;
using EventBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly ITicketTypeService _ticketTypeService;
    private readonly ICurrentUserService _currentUser;

    public EventsController(
        IEventService eventService,
        ITicketTypeService ticketTypeService,
        ICurrentUserService currentUser)
    {
        _eventService = eventService;
        _ticketTypeService = ticketTypeService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetPublicEvents([FromQuery] EventQueryParameters queryParams)
    {
        var result = await _eventService.GetPublicEvents(queryParams);
        return Ok(ApiResponse<PagedResult<EventSummaryDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _eventService.GetById(id);
        return Ok(ApiResponse<EventDetailsDto>.Ok(item));
    }

    [Authorize(Roles = AppRoles.Organizer)]
    [HttpGet("my-events")]
    public async Task<IActionResult> GetMyEvents()
    {
        var items = await _eventService.GetOrganizerEvents(_currentUser.UserId!);
        return Ok(ApiResponse<IReadOnlyList<EventSummaryDto>>.Ok(items));
    }

    [Authorize(Roles = $"{AppRoles.Organizer},{AppRoles.Admin}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
    {
        var created = await _eventService.CreateEvent(dto, _currentUser.UserId!);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<EventDetailsDto>.Ok(created, "Event created successfully."));
    }

    [Authorize(Roles = $"{AppRoles.Organizer},{AppRoles.Admin}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEventDto dto)
    {
        var isAdmin = _currentUser.Role == AppRoles.Admin;
        var updated = await _eventService.UpdateEvent(id, dto, _currentUser.UserId!, isAdmin);
        return Ok(ApiResponse<EventDetailsDto>.Ok(updated, "Event updated successfully."));
    }

    [Authorize(Roles = $"{AppRoles.Organizer},{AppRoles.Admin}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isAdmin = _currentUser.Role == AppRoles.Admin;
        await _eventService.Delete(id, _currentUser.UserId!, isAdmin);
        return Ok(ApiResponse<object?>.Ok(null, "Event deleted successfully."));
    }

    // --- Ticket Types under Event ---

    [HttpGet("{eventId:int}/tickets")]
    public async Task<IActionResult> GetTicketTypes(int eventId)
    {
        var items = await _ticketTypeService.GetByEventId(eventId);
        return Ok(ApiResponse<IReadOnlyList<TicketTypeDto>>.Ok(items));
    }

    [Authorize(Roles = $"{AppRoles.Organizer},{AppRoles.Admin}")]
    [HttpPost("{eventId:int}/tickets")]
    public async Task<IActionResult> CreateTicketType(int eventId, [FromBody] CreateTicketTypeDto dto)
    {
        var isAdmin = _currentUser.Role == AppRoles.Admin;
        var created = await _ticketTypeService.Create(eventId, dto, _currentUser.UserId!, isAdmin);
        return Ok(ApiResponse<TicketTypeDto>.Ok(created, "Ticket type created successfully."));
    }
}