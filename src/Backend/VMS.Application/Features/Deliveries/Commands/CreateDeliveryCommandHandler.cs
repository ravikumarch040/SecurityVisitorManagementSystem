using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Deliveries;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Deliveries.Commands;

public class CreateDeliveryCommandHandler : IRequestHandler<CreateDeliveryCommand, Result<DeliveryDto>>
{
    private readonly IAppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public CreateDeliveryCommandHandler(IAppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<Result<DeliveryDto>> Handle(CreateDeliveryCommand request, CancellationToken cancellationToken)
    {
        var recipient = await _userManager.FindByIdAsync(request.RecipientUserId);

        if (recipient == null)
            return Result.Failure<DeliveryDto>("Recipient user not found.");

        var locationExists = await _context.Locations
            .AnyAsync(l => l.Id == request.LocationId && l.TenantId == request.TenantId, cancellationToken);

        if (!locationExists)
            return Result.Failure<DeliveryDto>("Location not found.");

        var delivery = new Delivery
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            RecipientUserId = request.RecipientUserId,
            CourierName = request.CourierName,
            CourierCompany = request.CourierCompany,
            DeliveryType = request.DeliveryType ?? "Package",
            TrackingId = request.TrackingId,
            Notes = request.Notes,
            Status = DeliveryStatus.Logged
        };

        _context.Deliveries.Add(delivery);

        var notification = new Notification
        {
            TenantId = request.TenantId,
            RecipientUserId = request.RecipientUserId,
            Channel = NotificationChannel.InApp,
            Subject = "Delivery Received",
            Body = $"A {delivery.DeliveryType} delivery has been logged for you. Please pick it up at the reception.",
            Status = NotificationStatus.Pending
        };

        _context.Notifications.Add(notification);
        delivery.Status = DeliveryStatus.NotifiedRecipient;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new DeliveryDto(
            delivery.Id,
            delivery.LocationId,
            delivery.RecipientUserId,
            recipient.FullName,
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
