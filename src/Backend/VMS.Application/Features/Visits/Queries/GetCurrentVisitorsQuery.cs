using MediatR;
using VMS.Application.DTOs.Visits;

namespace VMS.Application.Features.Visits.Queries;

public record GetCurrentVisitorsQuery(Guid? LocationId) : IRequest<List<VisitDto>>;
