using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Deliveries;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Deliveries.Commands;

public class ConfirmPickupCommandHandler : IRequestHandler<ConfirmPickupCommand, Result<DeliveryDto>>
{
    private readonly IAppDbContext _context;

    public ConfirmPickupCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DeliveryDto>> Handle(ConfirmPickupCommand request, CancellationToken cancellationToken)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Recipient)
            .FirstOrDefaultAsync(d => d.Id == request.DeliveryId, cancellationToken);

        if (delivery == null)
            return Result.Failure<DeliveryDto>("Delivery not found.");

        if (delivery.Status == DeliveryStatus.PickedUp)
            return Result.Failure<DeliveryDto>("Delivery has already been picked up.");

        delivery.Status = DeliveryStatus.PickedUp;
        delivery.PickedUpAt = DateTime.UtcNow;
        delivery.PickedUpBy = request.PickedUpBy;
        delivery.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new DeliveryDto(
            delivery.Id,
            delivery.LocationId,
            delivery.RecipientUserId,
            delivery.Recipient.FullName,
            delivery.CourierName,
            delivery.CourierCompany,
            delivery.DeliveryType,
            delivery.TrackingId,
            delivery.Notes,
            delivery.Status,
            delivery.PickedUpAt,
            delivery.PickedUpBy,
            delivery.PickupSignaturePath,
            delivery.CreatedAt));
    }
}
