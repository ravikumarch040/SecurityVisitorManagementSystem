using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;
using VMS.Application.Features.Compliance.Commands;
using VMS.Application.Features.Compliance.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/locations/{locationId:guid}/compliance")]
[Authorize]
public class ComplianceController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public ComplianceController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("questionnaires")]
    public async Task<IActionResult> GetQuestionnaires(Guid locationId)
    {
        var result = await _mediator.Send(new GetQuestionnairesQuery(locationId));
        return Ok(result);
    }

    [HttpPost("questionnaires")]
    public async Task<IActionResult> CreateQuestionnaire(Guid locationId, [FromBody] CreateQuestionnaireRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateQuestionnaireCommand(
            _currentUser.TenantId.Value,
            locationId,
            request.Title,
            request.Description,
            request.Questions);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetQuestionnaires), new { locationId }, result.Value);
    }

    [HttpPost("questionnaires/respond")]
    public async Task<IActionResult> SubmitQuestionnaireResponse(Guid locationId, [FromBody] SubmitQuestionnaireResponseRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new SubmitQuestionnaireResponseCommand(
            _currentUser.TenantId.Value,
            request.VisitId,
            request.QuestionnaireId,
            request.Responses,
            request.IsPassed);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok();
    }

    [HttpGet("legal-documents")]
    public async Task<IActionResult> GetLegalDocuments(Guid locationId)
    {
        var result = await _mediator.Send(new GetLegalDocumentsQuery(locationId));
        return Ok(result);
    }

    [HttpPost("legal-documents")]
    public async Task<IActionResult> CreateLegalDocument(Guid locationId, [FromBody] CreateLegalDocumentRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateLegalDocumentCommand(
            _currentUser.TenantId.Value,
            locationId,
            request.Title,
            request.Content,
            request.RequiresSignature);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetLegalDocuments), new { locationId }, result.Value);
    }

    [HttpPost("legal-documents/{documentId:guid}/sign")]
    public async Task<IActionResult> SignDocument(Guid locationId, Guid documentId, [FromBody] SignDocumentRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new SignDocumentCommand(
            _currentUser.TenantId.Value,
            request.VisitId,
            documentId,
            request.SignaturePath);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok();
    }
}

public record SubmitQuestionnaireResponseRequest(Guid VisitId, Guid QuestionnaireId, string Responses, bool IsPassed);
public record SignDocumentRequest(Guid VisitId, string SignaturePath);
