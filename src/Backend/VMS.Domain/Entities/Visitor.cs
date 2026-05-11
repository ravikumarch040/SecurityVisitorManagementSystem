using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Visitor : TenantEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? PhotoPath { get; set; }
    public string? IdDocumentPath { get; set; }
    public string? IdNumber { get; set; }

    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
