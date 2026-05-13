using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Auth.Commands;

/// <summary>Confirms email for a user when token matches (production flow requires emailed link).</summary>
public record ConfirmEmailCommand(string UserId, string Token) : IRequest<Result>;
