using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record QrCheckInCommand(string QrContent, Guid? EntryPointId) : IRequest<Result<VisitDto>>;
