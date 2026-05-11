using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Deliveries;
using VMS.Application.Features.Deliveries.Commands;
using VMS.Application.Features.Deliveries.Queries;
using VMS.Domain.Enums;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/deliveries")]
[Authorize]
public class DeliveriesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public DeliveriesController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDelivery([FromBody] CreateDeliveryRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateDeliveryCommand(
            _currentUser.TenantId.Value,
            request.LocationId,
            request.RecipientUserId,
            request.CourierName,
            request.CourierCompany,
            request.DeliveryType ?? "Package",
            request.TrackingId,
            request.Notes);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetDeliveries), result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetDeliveries([FromQuery] DeliveryStatus? status, [FromQuery] Guid? locationId)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetDeliveriesQuery(_currentUser.TenantId.Value, status, locationId));
        return Ok(result);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingDeliveries()
    {
        if (_currentUser.UserId == null)
            return BadRequest(new { error = "User context not available" });

        var result = await _mediator.Send(new GetPendingDeliveriesQuery(_currentUser.UserId));
        return Ok(result);
    }

    [HttpPost("{id:guid}/pickup")]
    public async Task<IActionResult> ConfirmPickup(Guid id, [FromBody] ConfirmPickupRequest request)
    {
        var command = new ConfirmPickupCommand(id, request.PickedUpBy);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }
}
