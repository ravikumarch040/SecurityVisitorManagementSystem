namespace VMS.Application.Common.Interfaces;

public interface IMessagingIntegration
{
    Task SendMessageAsync(string channel, string message, CancellationToken cancellationToken = default);
}
