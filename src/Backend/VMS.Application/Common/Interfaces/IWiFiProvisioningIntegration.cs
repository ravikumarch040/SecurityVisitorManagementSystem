namespace VMS.Application.Common.Interfaces;

public interface IWiFiProvisioningIntegration
{
    Task<string> ProvisionGuestAccessAsync(string visitorName, string? email, CancellationToken cancellationToken = default);
}
