using MediatR;
using VMS.Application.DTOs.Notifications;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public record CreateEscalationRuleCommand(
    Guid TenantId,
    Guid LocationId,
    string Name,
    int EscalationDelayMinutes,
    string? BackupHostUserId,
    bool NotifySecurity,
    bool NotifyReception) : IRequest<Result<EscalationRuleDto>>;
