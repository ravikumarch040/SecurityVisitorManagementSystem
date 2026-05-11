using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class VisitDocument : TenantEntity
{
    public Guid VisitId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string? DocumentPath { get; set; }
    public string? SignaturePath { get; set; }
    public bool IsSigned { get; set; }
    public DateTime? SignedAt { get; set; }

    public Visit Visit { get; set; } = null!;
}
