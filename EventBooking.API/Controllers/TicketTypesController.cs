using EventBooking.Application.Common;
using EventBooking.Application.DTOs.Tickets;
using EventBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{AppRoles.Organizer},{AppRoles.Admin}")]
public class TicketTypesController : ControllerBase
{
    private readonly ITicketTypeService _ticketTypeService;
    private readonly ICurrentUserService _currentUser;

    public TicketTypesController(ITicketTypeService ticketTypeService, ICurrentUserService currentUser)
    {
        _ticketTypeService = ticketTypeService;
        _currentUser = currentUser;
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketTypeDto dto)
    {
        var isAdmin = _currentUser.Role == AppRoles.Admin;
        var updated = await _ticketTypeService.Update(id, dto, _currentUser.UserId!, isAdmin);
        return Ok(ApiResponse<TicketTypeDto>.Ok(updated, "Ticket type updated successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isAdmin = _currentUser.Role == AppRoles.Admin;
        await _ticketTypeService.Delete(id, _currentUser.UserId!, isAdmin);
        return Ok(ApiResponse<object?>.Ok(null, "Ticket type deleted successfully."));
    }
}