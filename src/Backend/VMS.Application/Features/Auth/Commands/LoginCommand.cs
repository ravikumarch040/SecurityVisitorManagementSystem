using MediatR;
using VMS.Application.DTOs.Auth;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;
