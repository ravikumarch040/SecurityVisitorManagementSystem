using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public class GetEscalationRulesQueryHandler : IRequestHandler<GetEscalationRulesQuery, List<EscalationRuleDto>>
{
    private readonly IAppDbContext _context;

    public GetEscalationRulesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EscalationRuleDto>> Handle(GetEscalationRulesQuery request, CancellationToken cancellationToken)
    {
        return await _context.EscalationRules
            .AsNoTracking()
            .Where(r => r.LocationId == request.LocationId && r.IsActive)
            .Select(r => new EscalationRuleDto(
                r.Id, r.LocationId, r.Name, r.EscalationDelayMinutes,
                r.BackupHostUserId, r.NotifySecurity, r.NotifyReception, r.IsActive))
            .ToListAsync(cancellationToken);
    }
}
