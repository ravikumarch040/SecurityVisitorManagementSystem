using MediatR;
using VMS.Application.DTOs.Auth;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public record ExchangeRefreshTokenCommand(string RefreshToken) : IRequest<Result<AuthResponse>>;
