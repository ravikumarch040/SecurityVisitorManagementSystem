using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class CustomField : TenantEntity
{
    public Guid VisitorTypeId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string FieldType { get; set; } = "text";
    public bool IsRequired { get; set; }
    public string? Options { get; set; }
    public int SortOrder { get; set; }

    public VisitorType VisitorType { get; set; } = null!;
}
