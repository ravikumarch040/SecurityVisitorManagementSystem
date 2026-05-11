using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Security.Queries;

public class GetSecurityAlertsQueryHandler : IRequestHandler<GetSecurityAlertsQuery, List<SecurityAlertDto>>
{
    private readonly IAppDbContext _context;

    public GetSecurityAlertsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SecurityAlertDto>> Handle(GetSecurityAlertsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.SecurityAlerts
            .AsNoTracking()
            .Where(a => a.TenantId == request.TenantId);

        if (request.IsResolved.HasValue)
            query = query.Where(a => a.IsResolved == request.IsResolved.Value);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new SecurityAlertDto(
                a.Id, a.AlertType, a.Severity, a.Title,
                a.Message, a.IsResolved, a.ResolvedBy, a.ResolvedAt,
                a.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
