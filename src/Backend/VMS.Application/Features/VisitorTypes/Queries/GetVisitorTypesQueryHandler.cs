using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.VisitorTypes;

namespace VMS.Application.Features.VisitorTypes.Queries;

public class GetVisitorTypesQueryHandler : IRequestHandler<GetVisitorTypesQuery, List<VisitorTypeDto>>
{
    private readonly IAppDbContext _context;

    public GetVisitorTypesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitorTypeDto>> Handle(GetVisitorTypesQuery request, CancellationToken cancellationToken)
    {
        return await _context.VisitorTypes
            .AsNoTracking()
            .Where(vt => vt.LocationId == request.LocationId)
            .OrderBy(vt => vt.SortOrder)
            .Select(vt => new VisitorTypeDto(
                vt.Id, vt.LocationId, vt.Name, vt.Description,
                vt.IsActive, vt.SortOrder,
                vt.WorkflowSteps.Count, vt.CustomFields.Count))
            .ToListAsync(cancellationToken);
    }
}
