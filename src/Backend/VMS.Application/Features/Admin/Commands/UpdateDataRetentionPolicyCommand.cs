using MediatR;
using VMS.Application.DTOs.Admin;
using VMS.SharedKernel;

namespace VMS.Application.Features.Admin.Commands;

public record UpdateDataRetentionPolicyCommand(
    Guid TenantId,
    int VisitorDataRetentionDays,
    int AuditLogRetentionDays,
    int NotificationRetentionDays,
    bool AutoDeleteExpiredData) : IRequest<Result<DataRetentionPolicyDto>>;
