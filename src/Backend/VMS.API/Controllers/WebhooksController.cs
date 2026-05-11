using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Integrations;
using VMS.Application.Features.Integrations.Commands;
using VMS.Application.Features.Integrations.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WebhooksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public WebhooksController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetWebhookSubscriptions()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetWebhookSubscriptionsQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWebhookSubscription([FromBody] CreateWebhookSubscriptionRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateWebhookSubscriptionCommand(
            _currentUser.TenantId.Value,
            request.Url,
            request.Secret,
            request.Events ?? new List<string>(),
            request.MaxRetries);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetWebhookSubscriptions), result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateWebhookSubscription(Guid id, [FromBody] UpdateWebhookSubscriptionRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new UpdateWebhookSubscriptionCommand(
            _currentUser.TenantId.Value,
            id,
            request.Url,
            request.Events ?? new List<string>(),
            request.IsActive,
            request.MaxRetries);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteWebhookSubscription(Guid id)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new DeleteWebhookSubscriptionCommand(_currentUser.TenantId.Value, id));
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
