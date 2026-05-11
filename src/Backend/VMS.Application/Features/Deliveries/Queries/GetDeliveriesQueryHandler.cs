using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Deliveries;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Deliveries.Queries;

public class GetDeliveriesQueryHandler : IRequestHandler<GetDeliveriesQuery, List<DeliveryDto>>
{
    private readonly IAppDbContext _context;

    public GetDeliveriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeliveryDto>> Handle(GetDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Deliveries
            .AsNoTracking()
            .Include(d => d.Recipient)
            .Where(d => d.TenantId == request.TenantId);

        if (request.Status.HasValue)
            query = query.Where(d => d.Status == request.Status.Value);

        if (request.LocationId.HasValue)
            query = query.Where(d => d.LocationId == request.LocationId.Value);

        return await query
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DeliveryDto(
                d.Id,
                d.LocationId,
                d.RecipientUserId,
                d.Recipient.FirstName + " " + d.Recipient.LastName,
                d.CourierName,
                d.CourierCompany,
                d.DeliveryType,
                d.TrackingId,
                d.Notes,
                d.Status,
                d.PickedUpAt,
                d.PickedUpBy,
                d.PickupSignaturePath,
                d.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
