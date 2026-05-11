namespace VMS.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    Guid? TenantId { get; }
    IEnumerable<string> Roles { get; }
    bool IsInRole(string role);
}
