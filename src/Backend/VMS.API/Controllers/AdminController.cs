using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;
using VMS.Application.Features.Admin.Commands;
using VMS.Application.Features.Admin.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public AdminController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("audit-log")]
    public async Task<IActionResult> GetAuditLog(
        [FromQuery] string? search,
        [FromQuery] string? entityType,
        [FromQuery] string? userId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetAuditLogsQuery(
            _currentUser.TenantId.Value, search, entityType, userId, startDate, endDate, page, pageSize));

        return Ok(result);
    }

    [HttpGet("data-retention")]
    public async Task<IActionResult> GetDataRetention()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetDataRetentionPolicyQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }

    [HttpPut("data-retention")]
    public async Task<IActionResult> UpdateDataRetention([FromBody] UpdateDataRetentionRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new UpdateDataRetentionPolicyCommand(
            _currentUser.TenantId.Value,
            request.VisitorDataRetentionDays,
            request.AuditLogRetentionDays,
            request.NotificationRetentionDays,
            request.AutoDeleteExpiredData);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost("data-export")]
    public async Task<IActionResult> ExportTenantData()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var jsonBytes = await _mediator.Send(new ExportTenantDataCommand(_currentUser.TenantId.Value));
        return File(jsonBytes, "application/json", "tenant-data-export.json");
    }

    [HttpGet("locations/{locationId:guid}/config/export")]
    public async Task<IActionResult> ExportLocationConfig(Guid locationId)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new ExportLocationConfigQuery(_currentUser.TenantId.Value, locationId));
        return Ok(result);
    }

    [HttpPost("locations/{locationId:guid}/config/import")]
    public async Task<IActionResult> ImportLocationConfig(Guid locationId, [FromBody] ConfigExportDto config)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new ImportLocationConfigCommand(_currentUser.TenantId.Value, locationId, config);
        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok();
    }
}
