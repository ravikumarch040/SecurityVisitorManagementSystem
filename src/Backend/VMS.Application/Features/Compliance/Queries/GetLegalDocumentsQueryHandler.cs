using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Compliance.Queries;

public class GetLegalDocumentsQueryHandler : IRequestHandler<GetLegalDocumentsQuery, List<LegalDocumentDto>>
{
    private readonly IAppDbContext _context;

    public GetLegalDocumentsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LegalDocumentDto>> Handle(GetLegalDocumentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.LegalDocuments
            .AsNoTracking()
            .Where(d => d.LocationId == request.LocationId && d.IsActive)
            .Select(d => new LegalDocumentDto(
                d.Id, d.LocationId, d.Title, d.Content,
                d.FilePath, d.Version, d.IsActive, d.RequiresSignature))
            .ToListAsync(cancellationToken);
    }
}
