using MediatR;
using VMS.Application.DTOs.Security;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public record CreateLegalDocumentCommand(
    Guid TenantId,
    Guid LocationId,
    string Title,
    string Content,
    bool RequiresSignature) : IRequest<Result<LegalDocumentDto>>;
