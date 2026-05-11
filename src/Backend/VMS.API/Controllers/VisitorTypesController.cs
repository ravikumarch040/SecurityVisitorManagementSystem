using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.VisitorTypes;
using VMS.Application.Features.VisitorTypes.Commands;
using VMS.Application.Features.VisitorTypes.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/locations/{locationId:guid}/visitor-types")]
[Authorize]
public class VisitorTypesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public VisitorTypesController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetVisitorTypes(Guid locationId)
    {
        var result = await _mediator.Send(new GetVisitorTypesQuery(locationId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVisitorType(Guid locationId, [FromBody] CreateVisitorTypeRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateVisitorTypeCommand(
            _currentUser.TenantId.Value, locationId,
            request.Name, request.Description, request.SortOrder);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetVisitorTypes), new { locationId }, result.Value);
    }

    [HttpGet("{visitorTypeId:guid}/workflow-steps")]
    public async Task<IActionResult> GetWorkflowSteps(Guid locationId, Guid visitorTypeId)
    {
        var result = await _mediator.Send(new GetWorkflowStepsQuery(visitorTypeId));
        return Ok(result);
    }

    [HttpPost("{visitorTypeId:guid}/workflow-steps")]
    public async Task<IActionResult> AddWorkflowStep(Guid locationId, Guid visitorTypeId, [FromBody] CreateWorkflowStepRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new AddWorkflowStepCommand(
            _currentUser.TenantId.Value, visitorTypeId,
            request.StepType, request.Name, request.Description,
            request.SortOrder, request.IsRequired, request.Configuration);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetWorkflowSteps), new { locationId, visitorTypeId }, result.Value);
    }
}
