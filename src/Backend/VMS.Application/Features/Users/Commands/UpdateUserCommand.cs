using MediatR;
using VMS.Application.DTOs.Users;
using VMS.SharedKernel;

namespace VMS.Application.Features.Users.Commands;

public record UpdateUserCommand(
    string UserId,
    string FirstName,
    string LastName,
    string? Department,
    string? JobTitle,
    bool IsActive,
    List<string> Roles) : IRequest<Result<UserDto>>;
