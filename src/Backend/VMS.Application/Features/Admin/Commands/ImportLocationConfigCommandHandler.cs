using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Admin.Commands;

public class ImportLocationConfigCommandHandler : IRequestHandler<ImportLocationConfigCommand, Result>
{
    private readonly IAppDbContext _context;

    public ImportLocationConfigCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ImportLocationConfigCommand request, CancellationToken cancellationToken)
    {
        var config = request.Config;
        if (config?.Locations == null || config.Locations.Count == 0)
            return Result.Failure("No location configuration found in import.");

        var location = await _context.Locations
            .Include(l => l.VisitorTypes)
                .ThenInclude(vt => vt.WorkflowSteps)
            .Include(l => l.VisitorTypes)
                .ThenInclude(vt => vt.CustomFields)
            .FirstOrDefaultAsync(l => l.Id == request.LocationId && l.TenantId == request.TenantId, cancellationToken);

        if (location == null)
            return Result.Failure("Location not found.");

        var locationConfig = config.Locations.FirstOrDefault(l => l.Id == request.LocationId);
        if (locationConfig == null)
            locationConfig = config.Locations.First();

        // Remove existing visitor types and their workflow steps (cascade will handle workflow steps)
        var existingVisitorTypes = await _context.VisitorTypes
            .Include(vt => vt.WorkflowSteps)
            .Where(vt => vt.LocationId == request.LocationId)
            .ToListAsync(cancellationToken);

        foreach (var vt in existingVisitorTypes)
        {
            _context.WorkflowSteps.RemoveRange(vt.WorkflowSteps);
            _context.CustomFields.RemoveRange(vt.CustomFields);
        }
        _context.VisitorTypes.RemoveRange(existingVisitorTypes);

        // Create new visitor types and workflow steps from import
        foreach (var vtConfig in locationConfig.VisitorTypes.OrderBy(vt => vt.SortOrder))
        {
            var visitorType = new VisitorType
            {
                TenantId = request.TenantId,
                LocationId = request.LocationId,
                Name = vtConfig.Name,
                Description = vtConfig.Description,
                IsActive = vtConfig.IsActive,
                SortOrder = vtConfig.SortOrder
            };
            _context.VisitorTypes.Add(visitorType);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var wsConfig in vtConfig.WorkflowSteps.OrderBy(ws => ws.SortOrder))
            {
                var workflowStep = new WorkflowStep
                {
                    TenantId = request.TenantId,
                    VisitorTypeId = visitorType.Id,
                    StepType = wsConfig.StepType,
                    Name = wsConfig.Name,
                    Description = wsConfig.Description,
                    SortOrder = wsConfig.SortOrder,
                    IsRequired = wsConfig.IsRequired,
                    Configuration = wsConfig.Configuration
                };
                _context.WorkflowSteps.Add(workflowStep);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
