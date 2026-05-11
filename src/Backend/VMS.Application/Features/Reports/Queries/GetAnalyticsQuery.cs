using MediatR;
using VMS.Application.DTOs.Reports;

namespace VMS.Application.Features.Reports.Queries;

public record GetAnalyticsQuery(Guid TenantId, Guid? LocationId = null) : IRequest<AnalyticsDto>;
