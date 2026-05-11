using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VMS.Domain.Entities;

namespace VMS.Infrastructure.Persistence.Configurations;

public class VisitConfiguration : IEntityTypeConfiguration<Visit>
{
    public void Configure(EntityTypeBuilder<Visit> builder)
    {
        builder.HasKey(v => v.Id);
        builder.HasIndex(v => v.InvitationToken).IsUnique().HasFilter("\"InvitationToken\" IS NOT NULL");
        builder.HasIndex(v => new { v.TenantId, v.Status });
        builder.HasIndex(v => new { v.LocationId, v.CheckInTime });

        builder.HasOne(v => v.Host)
            .WithMany()
            .HasForeignKey(v => v.HostUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
