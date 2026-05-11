using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Locations;
using VMS.Application.Features.Locations.Commands;
using VMS.Application.Features.Locations.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public LocationsController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetLocations()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetLocationsQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLocation([FromBody] CreateLocationRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateLocationCommand(
            _currentUser.TenantId.Value,
            request.Name,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.ZipCode,
            request.PhoneNumber,
            request.TimeZone,
            request.DefaultLanguage);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetLocations), result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateLocation(Guid id, [FromBody] UpdateLocationRequest request)
    {
        var command = new UpdateLocationCommand(
            id,
            request.Name,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.ZipCode,
            request.PhoneNumber,
            request.TimeZone,
            request.DefaultLanguage);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLocation(Guid id)
    {
        var result = await _mediator.Send(new DeleteLocationCommand(id));
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
