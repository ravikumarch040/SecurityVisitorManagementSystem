using MediatR;
using VMS.Application.DTOs.Auth;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string TenantName) : IRequest<Result<AuthResponse>>;
