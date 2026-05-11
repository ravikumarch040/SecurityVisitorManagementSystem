using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.VisitorTypes;

namespace VMS.Application.Features.VisitorTypes.Queries;

public class GetWorkflowStepsQueryHandler : IRequestHandler<GetWorkflowStepsQuery, List<WorkflowStepDto>>
{
    private readonly IAppDbContext _context;

    public GetWorkflowStepsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkflowStepDto>> Handle(GetWorkflowStepsQuery request, CancellationToken cancellationToken)
    {
        return await _context.WorkflowSteps
            .AsNoTracking()
            .Where(ws => ws.VisitorTypeId == request.VisitorTypeId)
            .OrderBy(ws => ws.SortOrder)
            .Select(ws => new WorkflowStepDto(
                ws.Id, ws.StepType, ws.Name, ws.Description,
                ws.SortOrder, ws.IsRequired, ws.Configuration))
            .ToListAsync(cancellationToken);
    }
}
