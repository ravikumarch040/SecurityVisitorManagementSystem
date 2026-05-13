using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string UserId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }

    public AppUser User { get; set; } = null!;
}
