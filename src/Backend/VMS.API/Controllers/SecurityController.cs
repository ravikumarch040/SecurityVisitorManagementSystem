using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;
using VMS.Application.Features.Security.Commands;
using VMS.Application.Features.Security.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecurityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public SecurityController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("watchlist")]
    public async Task<IActionResult> GetWatchlistEntries()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetWatchlistEntriesQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }

    [HttpPost("watchlist")]
    public async Task<IActionResult> CreateWatchlistEntry([FromBody] CreateWatchlistEntryRequest request)
    {
        if (!_currentUser.TenantId.HasValue || _currentUser.UserId == null)
            return BadRequest(new { error = "Authentication context not available" });

        var command = new CreateWatchlistEntryCommand(
            _currentUser.TenantId.Value,
            _currentUser.UserId,
            request.FullName,
            request.Email,
            request.Phone,
            request.IdNumber,
            request.Company,
            request.Reason,
            request.Notes,
            request.IsBlocked,
            request.ExpiresAt);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetWatchlistEntries), result.Value);
    }

    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts([FromQuery] bool? isResolved)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetSecurityAlertsQuery(_currentUser.TenantId.Value, isResolved));
        return Ok(result);
    }

    [HttpPost("alerts/{id:guid}/resolve")]
    public async Task<IActionResult> ResolveAlert(Guid id, [FromBody] ResolveAlertRequest request)
    {
        if (_currentUser.UserId == null)
            return BadRequest(new { error = "Authentication context not available" });

        var result = await _mediator.Send(new ResolveAlertCommand(id, _currentUser.UserId, request.Notes));
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    [HttpGet("evacuation/{locationId:guid}")]
    public async Task<IActionResult> GetEvacuationRollCall(Guid locationId)
    {
        var result = await _mediator.Send(new GetEvacuationRollCallQuery(locationId));
        return Ok(result);
    }
}

public record ResolveAlertRequest(string? Notes);
