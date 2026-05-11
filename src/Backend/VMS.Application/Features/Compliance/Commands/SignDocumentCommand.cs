using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Compliance.Commands;

public record SignDocumentCommand(
    Guid TenantId,
    Guid VisitId,
    Guid DocumentId,
    string SignaturePath) : IRequest<Result>;
