using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Tenant : AggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Subdomain { get; set; }
    public string? LogoUrl { get; set; }
    public string? PrimaryColor { get; set; }
    public string? SecondaryColor { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
