using MediatR;
using VMS.Application.DTOs.Deliveries;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Deliveries.Queries;

public record GetDeliveriesQuery(
    Guid TenantId,
    DeliveryStatus? Status = null,
    Guid? LocationId = null) : IRequest<List<DeliveryDto>>;
