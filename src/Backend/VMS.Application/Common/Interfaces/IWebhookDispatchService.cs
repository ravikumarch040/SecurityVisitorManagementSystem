namespace VMS.Application.Common.Interfaces;

public interface IWebhookDispatchService
{
    Task DispatchAsync(Guid tenantId, string eventName, object payload, CancellationToken cancellationToken = default);
}
