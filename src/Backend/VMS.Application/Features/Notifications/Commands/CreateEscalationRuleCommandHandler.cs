using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public class CreateEscalationRuleCommandHandler : IRequestHandler<CreateEscalationRuleCommand, Result<EscalationRuleDto>>
{
    private readonly IAppDbContext _context;

    public CreateEscalationRuleCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<EscalationRuleDto>> Handle(CreateEscalationRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new EscalationRule
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            Name = request.Name,
            EscalationDelayMinutes = request.EscalationDelayMinutes,
            BackupHostUserId = request.BackupHostUserId,
            NotifySecurity = request.NotifySecurity,
            NotifyReception = request.NotifyReception
        };

        _context.EscalationRules.Add(rule);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new EscalationRuleDto(
            rule.Id, rule.LocationId, rule.Name, rule.EscalationDelayMinutes,
            rule.BackupHostUserId, rule.NotifySecurity, rule.NotifyReception, rule.IsActive));
    }
}
