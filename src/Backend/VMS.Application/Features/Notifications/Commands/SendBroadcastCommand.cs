using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public record SendBroadcastCommand(
    Guid TenantId,
    Guid LocationId,
    string Subject,
    string Body) : IRequest<Result<int>>;
