using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Users;
using VMS.Application.Features.Users.Commands;
using VMS.Application.Features.Users.Queries;
using VMS.Domain.Enums;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{AppRole.SystemAdmin},{AppRole.TenantAdmin}")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public UsersController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var result = await _mediator.Send(new GetUsersQuery(_currentUser.TenantId.Value));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        if (!_currentUser.TenantId.HasValue)
            return BadRequest(new { error = "Tenant context not available" });

        var command = new CreateUserCommand(
            _currentUser.TenantId.Value,
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Department,
            request.JobTitle,
            request.Roles);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetUsers), result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserRequest request)
    {
        var command = new UpdateUserCommand(
            id,
            request.FirstName,
            request.LastName,
            request.Department,
            request.JobTitle,
            request.IsActive,
            request.Roles);

        var result = await _mediator.Send(command);
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }
}
