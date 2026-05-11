using MediatR;
using VMS.Application.DTOs.Reports;

namespace VMS.Application.Features.Reports.Queries;

public record GetVisitorLogQuery(
    Guid TenantId,
    DateTime? From,
    DateTime? To,
    Guid? LocationId,
    string? Search,
    int Page = 1,
    int PageSize = 50) : IRequest<List<VisitorLogDto>>;
