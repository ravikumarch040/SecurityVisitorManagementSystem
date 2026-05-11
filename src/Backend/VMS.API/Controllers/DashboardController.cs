using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.Features.Dashboard.Queries;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public DashboardController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetDashboardSummaryQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }
}
