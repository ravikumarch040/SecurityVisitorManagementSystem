using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Admin.Commands;

public class UpdateDataRetentionPolicyCommandHandler : IRequestHandler<UpdateDataRetentionPolicyCommand, Result<DataRetentionPolicyDto>>
{
    private readonly IAppDbContext _context;

    public UpdateDataRetentionPolicyCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DataRetentionPolicyDto>> Handle(UpdateDataRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await _context.DataRetentionPolicies
            .FirstOrDefaultAsync(p => p.TenantId == request.TenantId, cancellationToken);

        if (policy == null)
        {
            policy = new DataRetentionPolicy
            {
                TenantId = request.TenantId,
                VisitorDataRetentionDays = request.VisitorDataRetentionDays,
                AuditLogRetentionDays = request.AuditLogRetentionDays,
                NotificationRetentionDays = request.NotificationRetentionDays,
                AutoDeleteExpiredData = request.AutoDeleteExpiredData
            };
            _context.DataRetentionPolicies.Add(policy);
        }
        else
        {
            policy.VisitorDataRetentionDays = request.VisitorDataRetentionDays;
            policy.AuditLogRetentionDays = request.AuditLogRetentionDays;
            policy.NotificationRetentionDays = request.NotificationRetentionDays;
            policy.AutoDeleteExpiredData = request.AutoDeleteExpiredData;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new DataRetentionPolicyDto(
            policy.Id,
            policy.VisitorDataRetentionDays,
            policy.AuditLogRetentionDays,
            policy.NotificationRetentionDays,
            policy.AutoDeleteExpiredData,
            policy.LastPurgeRun));
    }
}
