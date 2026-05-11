using MediatR;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public record GetUserNotificationsQuery(string UserId) : IRequest<List<NotificationDto>>;
