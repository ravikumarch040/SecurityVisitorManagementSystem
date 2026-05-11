using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Visits;
using VMS.Application.Features.Visits.Commands;
using VMS.Application.Features.Visits.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;
    private readonly IQrCodeService _qrCodeService;

    public VisitsController(IMediator mediator, ICurrentUserService currentUser, IQrCodeService qrCodeService)
    {
        _mediator = mediator;
        _currentUser = currentUser;
        _qrCodeService = qrCodeService;
    }

    [HttpPost("invite")]
    [Authorize]
    public async Task<IActionResult> CreateInvitation([FromBody] CreateVisitInvitationRequest request)
    {
        if (!_currentUser.TenantId.HasValue || _currentUser.UserId == null)
            return BadRequest(new { error = "Authentication context not available" });

        var command = new CreateVisitInvitationCommand(
            _currentUser.TenantId.Value,
            _currentUser.UserId,
            request.VisitorFirstName,
            request.VisitorLastName,
            request.VisitorEmail,
            request.VisitorPhone,
            request.VisitorCompany,
            request.LocationId,
            request.VisitorTypeId,
            request.Purpose,
            request.ExpectedArrival,
            request.ExpectedDeparture);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpGet("invite/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetVisitByToken(string token)
    {
        var result = await _mediator.Send(new GetVisitByTokenQuery(token));
        if (result.IsFailure)
            return NotFound(new { error = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("pre-register/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> PreRegister(string token, [FromBody] PreRegisterRequest request)
    {
        var command = new PreRegisterCommand(
            token,
            request.VisitorPhone,
            request.VisitorCompany,
            request.CustomFieldValues);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/qr")]
    [Authorize]
    public IActionResult GetQrCode(Guid id)
    {
        var qrContent = _qrCodeService.GenerateVisitQrContent(id);
        var qrImage = _qrCodeService.GenerateQrCode(qrContent);
        return File(qrImage, "image/png");
    }

    [HttpPost("kiosk/check-in/qr")]
    [AllowAnonymous]
    public async Task<IActionResult> QrCheckIn([FromBody] QrCheckInRequest request)
    {
        var command = new QrCheckInCommand(request.QrContent, request.EntryPointId);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("kiosk/check-in/walk-in")]
    [AllowAnonymous]
    public async Task<IActionResult> WalkInCheckIn([FromBody] WalkInCheckInRequest request)
    {
        var tenantId = _currentUser.TenantId ?? Guid.Empty;
        var command = new WalkInCheckInCommand(
            tenantId,
            request.VisitorFirstName, request.VisitorLastName,
            request.VisitorEmail, request.VisitorPhone, request.VisitorCompany,
            request.LocationId, request.VisitorTypeId, request.EntryPointId,
            request.HostUserId, request.Purpose);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("kiosk/check-out")]
    [AllowAnonymous]
    public async Task<IActionResult> KioskCheckOut([FromBody] CheckOutRequest request)
    {
        var command = new CheckOutCommand(request.VisitId);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/check-out")]
    [Authorize]
    public async Task<IActionResult> CheckOut(Guid id)
    {
        var command = new CheckOutCommand(id);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/photo")]
    [Authorize]
    public async Task<IActionResult> UploadPhoto(Guid id, IFormFile photo)
    {
        if (photo == null || photo.Length == 0)
            return BadRequest(new { error = "No photo provided." });

        using var stream = photo.OpenReadStream();
        var command = new UploadVisitorPhotoCommand(id, stream, photo.FileName);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        return Ok(new { photoUrl = result.Value });
    }

    [HttpGet("current")]
    [Authorize]
    public async Task<IActionResult> GetCurrentVisitors([FromQuery] Guid? locationId)
    {
        var result = await _mediator.Send(new GetCurrentVisitorsQuery(locationId));
        return Ok(result);
    }
}
