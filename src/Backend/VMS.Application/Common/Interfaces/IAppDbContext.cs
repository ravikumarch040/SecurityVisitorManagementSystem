using Microsoft.EntityFrameworkCore;
using VMS.Domain.Entities;

namespace VMS.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Location> Locations { get; }
    DbSet<EntryPoint> EntryPoints { get; }
    DbSet<Visitor> Visitors { get; }
    DbSet<VisitorType> VisitorTypes { get; }
    DbSet<WorkflowStep> WorkflowSteps { get; }
    DbSet<CustomField> CustomFields { get; }
    DbSet<Visit> Visits { get; }
    DbSet<VisitDocument> VisitDocuments { get; }
    DbSet<VisitLog> VisitLogs { get; }
    DbSet<WatchlistEntry> WatchlistEntries { get; }
    DbSet<SecurityAlert> SecurityAlerts { get; }
    DbSet<NotificationTemplate> NotificationTemplates { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<EscalationRule> EscalationRules { get; }
    DbSet<Questionnaire> Questionnaires { get; }
    DbSet<QuestionnaireResponse> QuestionnaireResponses { get; }
    DbSet<LegalDocument> LegalDocuments { get; }
    DbSet<Delivery> Deliveries { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<DataRetentionPolicy> DataRetentionPolicies { get; }
    DbSet<WebhookSubscription> WebhookSubscriptions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
