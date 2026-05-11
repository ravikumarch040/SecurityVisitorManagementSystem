using MediatR;
using VMS.Application.DTOs.Deliveries;

namespace VMS.Application.Features.Deliveries.Queries;

public record GetPendingDeliveriesQuery(string RecipientUserId) : IRequest<List<DeliveryDto>>;
