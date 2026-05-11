using MediatR;
using VMS.Application.DTOs.Dashboard;

namespace VMS.Application.Features.Dashboard.Queries;

public record GetDashboardSummaryQuery(Guid TenantId) : IRequest<DashboardSummaryDto>;
