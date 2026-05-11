using MediatR;
using VMS.Application.DTOs.Users;
using VMS.SharedKernel;

namespace VMS.Application.Features.Users.Commands;

public record CreateUserCommand(
    Guid TenantId,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Department,
    string? JobTitle,
    List<string> Roles) : IRequest<Result<UserDto>>;
