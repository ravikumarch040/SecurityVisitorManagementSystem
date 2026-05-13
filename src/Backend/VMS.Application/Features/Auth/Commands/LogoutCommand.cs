using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;
