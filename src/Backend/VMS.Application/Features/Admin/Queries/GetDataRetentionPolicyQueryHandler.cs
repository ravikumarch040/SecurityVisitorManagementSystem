using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;

namespace VMS.Application.Features.Admin.Queries;

public class GetDataRetentionPolicyQueryHandler : IRequestHandler<GetDataRetentionPolicyQuery, DataRetentionPolicyDto?>
{
    private readonly IAppDbContext _context;

    public GetDataRetentionPolicyQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<DataRetentionPolicyDto?> Handle(GetDataRetentionPolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await _context.DataRetentionPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.TenantId == request.TenantId, cancellationToken);

        if (policy == null)
            return null;

        return new DataRetentionPolicyDto(
            policy.Id,
            policy.VisitorDataRetentionDays,
            policy.AuditLogRetentionDays,
            policy.NotificationRetentionDays,
            policy.AutoDeleteExpiredData,
            policy.LastPurgeRun);
    }
}
