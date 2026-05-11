using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public class CreateLegalDocumentCommandHandler : IRequestHandler<CreateLegalDocumentCommand, Result<LegalDocumentDto>>
{
    private readonly IAppDbContext _context;

    public CreateLegalDocumentCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<LegalDocumentDto>> Handle(CreateLegalDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = new LegalDocument
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            Title = request.Title,
            Content = request.Content,
            RequiresSignature = request.RequiresSignature
        };

        _context.LegalDocuments.Add(doc);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new LegalDocumentDto(
            doc.Id, doc.LocationId, doc.Title, doc.Content,
            doc.FilePath, doc.Version, doc.IsActive, doc.RequiresSignature));
    }
}
