using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Deliveries;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Deliveries.Queries;

public class GetPendingDeliveriesQueryHandler : IRequestHandler<GetPendingDeliveriesQuery, List<DeliveryDto>>
{
    private readonly IAppDbContext _context;

    public GetPendingDeliveriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeliveryDto>> Handle(GetPendingDeliveriesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Deliveries
            .AsNoTracking()
            .Include(d => d.Recipient)
            .Where(d => d.RecipientUserId == request.RecipientUserId
                        && (d.Status == DeliveryStatus.Logged || d.Status == DeliveryStatus.NotifiedRecipient))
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
