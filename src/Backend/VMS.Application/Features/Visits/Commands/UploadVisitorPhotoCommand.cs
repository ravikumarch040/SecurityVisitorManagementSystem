using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record UploadVisitorPhotoCommand(Guid VisitId, Stream PhotoStream, string FileName) : IRequest<Result<string>>;
