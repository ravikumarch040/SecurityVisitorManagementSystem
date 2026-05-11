using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;

namespace VMS.Application.Features.Admin.Queries;

public class ExportLocationConfigQueryHandler : IRequestHandler<ExportLocationConfigQuery, ConfigExportDto>
{
    private readonly IAppDbContext _context;

    public ExportLocationConfigQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ConfigExportDto> Handle(ExportLocationConfigQuery request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken);

        var location = await _context.Locations
            .AsNoTracking()
            .Include(l => l.VisitorTypes)
                .ThenInclude(vt => vt.WorkflowSteps)
            .Include(l => l.VisitorTypes)
                .ThenInclude(vt => vt.CustomFields)
            .FirstOrDefaultAsync(l => l.Id == request.LocationId && l.TenantId == request.TenantId, cancellationToken);

        if (location == null)
            return new ConfigExportDto(tenant?.Name ?? "Unknown", new List<LocationConfigExportDto>());

        var locationConfig = new LocationConfigExportDto(
            location.Id,
            location.Name,
            location.Address,
            location.City,
            location.State,
            location.Country,
            location.ZipCode,
            location.PhoneNumber,
            location.TimeZone,
            location.DefaultLanguage,
            location.VisitorTypes
                .OrderBy(vt => vt.SortOrder)
                .Select(vt => new VisitorTypeConfigExportDto(
                    vt.Id,
                    vt.Name,
                    vt.Description,
                    vt.IsActive,
                    vt.SortOrder,
                    vt.WorkflowSteps
                        .OrderBy(ws => ws.SortOrder)
                        .Select(ws => new WorkflowStepConfigExportDto(
                            ws.Id,
                            ws.StepType,
                            ws.Name,
                            ws.Description,
                            ws.SortOrder,
                            ws.IsRequired,
                            ws.Configuration))
                        .ToList()))
                .ToList());

        return new ConfigExportDto(
            tenant?.Name ?? "Unknown",
            new List<LocationConfigExportDto> { locationConfig });
    }
}
