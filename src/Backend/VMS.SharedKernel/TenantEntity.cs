namespace VMS.SharedKernel;

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}
