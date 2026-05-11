using MediatR;
using VMS.Application.DTOs.VisitorTypes;

namespace VMS.Application.Features.VisitorTypes.Queries;

public record GetVisitorTypesQuery(Guid LocationId) : IRequest<List<VisitorTypeDto>>;
