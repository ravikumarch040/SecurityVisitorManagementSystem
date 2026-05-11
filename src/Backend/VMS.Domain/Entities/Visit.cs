using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Visit : TenantEntity
{
    public Guid VisitorId { get; set; }
    public Guid LocationId { get; set; }
    public Guid? EntryPointId { get; set; }
    public Guid VisitorTypeId { get; set; }
    public string? HostUserId { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Invited;
    public string? Purpose { get; set; }
    public DateTime? ExpectedArrival { get; set; }
    public DateTime? ExpectedDeparture { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string? QrCode { get; set; }
    public string? BadgePath { get; set; }
    public string? Notes { get; set; }
    public string? InvitationToken { get; set; }
    public bool IsPreRegistered { get; set; }
    public string? CustomFieldValues { get; set; }

    public Visitor Visitor { get; set; } = null!;
    public Location Location { get; set; } = null!;
    public EntryPoint? EntryPoint { get; set; }
    public VisitorType VisitorType { get; set; } = null!;
    public AppUser? Host { get; set; }
    public ICollection<VisitDocument> Documents { get; set; } = new List<VisitDocument>();
    public ICollection<VisitLog> Logs { get; set; } = new List<VisitLog>();
}
