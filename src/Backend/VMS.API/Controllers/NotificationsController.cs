using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;
using VMS.Application.Features.Notifications.Commands;
using VMS.Application.Features.Notifications.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public NotificationsController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        if (_currentUser.UserId == null)
            return BadRequest(new { error = "Authentication context not available" });

        var result = await _mediator.Send(new GetUserNotificationsQuery(_currentUser.UserId));
        return Ok(result);
    }

    [HttpGet("locations/{locationId:guid}/templates")]
    public async Task<IActionResult> GetNotificationTemplates(Guid locationId)
    {
        var result = await _mediator.Send(new GetNotificationTemplatesQuery(locationId));
        return Ok(result);
    }

    [HttpPost("locations/{locationId:guid}/templates")]
    public async Task<IActionResult> CreateNotificationTemplate(Guid locationId, [FromBody] CreateNotificationTemplateRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateNotificationTemplateCommand(
            _currentUser.TenantId.Value,
            locationId,
            request.Name,
            request.Subject,
            request.Body,
            request.Channel,
            request.EventTrigger);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetNotificationTemplates), new { locationId }, result.Value);
    }

    [HttpGet("locations/{locationId:guid}/escalation-rules")]
    public async Task<IActionResult> GetEscalationRules(Guid locationId)
    {
        var result = await _mediator.Send(new GetEscalationRulesQuery(locationId));
        return Ok(result);
    }

    [HttpPost("locations/{locationId:guid}/escalation-rules")]
    public async Task<IActionResult> CreateEscalationRule(Guid locationId, [FromBody] CreateEscalationRuleRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateEscalationRuleCommand(
            _currentUser.TenantId.Value,
            locationId,
            request.Name,
            request.EscalationDelayMinutes,
            request.BackupHostUserId,
            request.NotifySecurity,
            request.NotifyReception);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetEscalationRules), new { locationId }, result.Value);
    }

    [HttpPost("locations/{locationId:guid}/broadcast")]
    public async Task<IActionResult> SendBroadcast(Guid locationId, [FromBody] BroadcastMessageRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new SendBroadcastCommand(
            _currentUser.TenantId.Value,
            locationId,
            request.Subject,
            request.Body);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { notificationsSent = result.Value });
    }
}
