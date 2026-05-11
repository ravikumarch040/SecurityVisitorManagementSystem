using MediatR;
using VMS.Application.DTOs.Visits;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public record CheckOutCommand(Guid VisitId) : IRequest<Result<VisitDto>>;
