using MediatR;
using VMS.Application.DTOs.Admin;
using VMS.SharedKernel;

namespace VMS.Application.Features.Admin.Queries;

public record GetAuditLogsQuery(
    Guid TenantId,
    string? Search,
    string? EntityType,
    string? UserId,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 50) : IRequest<PagedResult<AuditLogDto>>;
