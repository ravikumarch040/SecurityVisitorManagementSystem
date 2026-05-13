using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;
using VMS.Domain.Enums;

namespace VMS.API.Jobs;

/// <summary>
/// Drains pending email notifications (SMS/chat routing is future work).
/// </summary>
public sealed class NotificationDispatchJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationDispatchJob> _logger;

    public NotificationDispatchJob(IServiceScopeFactory scopeFactory, ILogger<NotificationDispatchJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task DispatchPendingAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var email = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var pending = await db.Notifications
            .Where(n => n.Status == NotificationStatus.Pending && n.Channel == NotificationChannel.Email)
            .OrderBy(n => n.Id)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var n in pending)
        {
            try
            {
                var user = await userManager.FindByIdAsync(n.RecipientUserId);
                if (user?.Email is null)
                {
                    n.Status = NotificationStatus.Failed;
                    n.ErrorMessage = "Recipient user has no email.";
                    continue;
                }

                await email.SendEmailAsync(user.Email, n.Subject, n.Body, cancellationToken);
                n.Status = NotificationStatus.Sent;
                n.SentAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                n.RetryCount++;
                n.ErrorMessage = ex.Message;
                if (n.RetryCount >= 5)
                    n.Status = NotificationStatus.Failed;
                _logger.LogWarning(ex, "Failed to send notification {Id}", n.Id);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
