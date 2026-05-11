using MediatR;
using VMS.Application.DTOs.Visits;

namespace VMS.Application.Features.Security.Queries;

public record GetEvacuationRollCallQuery(Guid LocationId) : IRequest<List<VisitDto>>;
