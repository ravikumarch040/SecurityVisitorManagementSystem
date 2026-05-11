using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Compliance.Queries;

public class GetQuestionnairesQueryHandler : IRequestHandler<GetQuestionnairesQuery, List<QuestionnaireDto>>
{
    private readonly IAppDbContext _context;

    public GetQuestionnairesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<QuestionnaireDto>> Handle(GetQuestionnairesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Questionnaires
            .AsNoTracking()
            .Where(q => q.LocationId == request.LocationId && q.IsActive)
            .Select(q => new QuestionnaireDto(
                q.Id, q.LocationId, q.Title, q.Description, q.Questions, q.IsActive))
            .ToListAsync(cancellationToken);
    }
}
