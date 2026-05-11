namespace VMS.Application.Common.Interfaces;

public interface IAccessControlIntegration
{
    Task GrantTemporaryAccessAsync(Guid visitId, DateTime until, CancellationToken cancellationToken = default);
    Task RevokeAccessAsync(Guid visitId, CancellationToken cancellationToken = default);
}
