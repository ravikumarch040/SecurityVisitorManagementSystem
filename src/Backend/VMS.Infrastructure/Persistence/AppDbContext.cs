using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;

namespace VMS.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser>, IAppDbContext
{
    private readonly ITenantContext _tenantContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<EntryPoint> EntryPoints => Set<EntryPoint>();
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<VisitorType> VisitorTypes => Set<VisitorType>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<CustomField> CustomFields => Set<CustomField>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<VisitDocument> VisitDocuments => Set<VisitDocument>();
    public DbSet<VisitLog> VisitLogs => Set<VisitLog>();
    public DbSet<WatchlistEntry> WatchlistEntries => Set<WatchlistEntry>();
    public DbSet<SecurityAlert> SecurityAlerts => Set<SecurityAlert>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<EscalationRule> EscalationRules => Set<EscalationRule>();
    public DbSet<Questionnaire> Questionnaires => Set<Questionnaire>();
    public DbSet<QuestionnaireResponse> QuestionnaireResponses => Set<QuestionnaireResponse>();
    public DbSet<LegalDocument> LegalDocuments => Set<LegalDocument>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<DataRetentionPolicy> DataRetentionPolicies => Set<DataRetentionPolicy>();
    public DbSet<WebhookSubscription> WebhookSubscriptions => Set<WebhookSubscription>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global query filters — bind to ITenantContext per DbContext scope; compare Guid to Guid? (no .Value) to avoid nullable throws in translation.
        builder.Entity<Location>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<EntryPoint>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<Visitor>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<VisitorType>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<WorkflowStep>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<CustomField>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<Visit>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<VisitDocument>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<VisitLog>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<WatchlistEntry>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<SecurityAlert>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<NotificationTemplate>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<Notification>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<EscalationRule>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<Questionnaire>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<QuestionnaireResponse>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<LegalDocument>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<Delivery>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<DataRetentionPolicy>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        builder.Entity<WebhookSubscription>().HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<VMS.SharedKernel.BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
