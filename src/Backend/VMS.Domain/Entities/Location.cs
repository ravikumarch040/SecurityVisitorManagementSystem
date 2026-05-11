using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Location : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? TimeZone { get; set; }
    public bool IsActive { get; set; } = true;
    public string? DefaultLanguage { get; set; } = "en";
    public TimeOnly? AutoCheckoutTime { get; set; }

    public ICollection<EntryPoint> EntryPoints { get; set; } = new List<EntryPoint>();
    public ICollection<VisitorType> VisitorTypes { get; set; } = new List<VisitorType>();
}
