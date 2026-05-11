using MediatR;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Compliance.Queries;

public record GetLegalDocumentsQuery(Guid LocationId) : IRequest<List<LegalDocumentDto>>;
