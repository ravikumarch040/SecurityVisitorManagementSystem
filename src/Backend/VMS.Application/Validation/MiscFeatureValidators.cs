using FluentValidation;
using VMS.Application.Features.Compliance.Commands;
using VMS.Application.Features.Compliance.Queries;
using VMS.Application.Features.Deliveries.Commands;
using VMS.Application.Features.Deliveries.Queries;
using VMS.Application.Features.Integrations.Commands;
using VMS.Application.Features.Integrations.Queries;
using VMS.Application.Features.Notifications.Commands;
using VMS.Application.Features.Notifications.Queries;
using VMS.Application.Features.Reports.Queries;
using VMS.Application.Features.Security.Commands;
using VMS.Application.Features.Security.Queries;
using VMS.Application.Features.VisitorTypes.Commands;
using VMS.Application.Features.VisitorTypes.Queries;

namespace VMS.Application.Validation;

public sealed class CreateWatchlistEntryCommandValidator : AbstractValidator<CreateWatchlistEntryCommand>
{
    public CreateWatchlistEntryCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.AddedBy).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty();
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public sealed class ResolveAlertCommandValidator : AbstractValidator<ResolveAlertCommand>
{
    public ResolveAlertCommandValidator()
    {
        RuleFor(x => x.AlertId).NotEmpty();
        RuleFor(x => x.ResolvedBy).NotEmpty();
    }
}

public sealed class GetWatchlistEntriesQueryValidator : AbstractValidator<GetWatchlistEntriesQuery>
{
    public GetWatchlistEntriesQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class GetSecurityAlertsQueryValidator : AbstractValidator<GetSecurityAlertsQuery>
{
    public GetSecurityAlertsQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class GetEvacuationRollCallQueryValidator : AbstractValidator<GetEvacuationRollCallQuery>
{
    public GetEvacuationRollCallQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class GetVisitorLogQueryValidator : AbstractValidator<GetVisitorLogQuery>
{
    public GetVisitorLogQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 500);
    }
}

public sealed class ExportVisitorLogQueryValidator : AbstractValidator<ExportVisitorLogQuery>
{
    public ExportVisitorLogQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class GetAnalyticsQueryValidator : AbstractValidator<GetAnalyticsQuery>
{
    public GetAnalyticsQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class CreateLegalDocumentCommandValidator : AbstractValidator<CreateLegalDocumentCommand>
{
    public CreateLegalDocumentCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Content).NotEmpty();
    }
}

public sealed class SignDocumentCommandValidator : AbstractValidator<SignDocumentCommand>
{
    public SignDocumentCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.VisitId).NotEmpty();
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.SignaturePath).NotEmpty();
    }
}

public sealed class CreateQuestionnaireCommandValidator : AbstractValidator<CreateQuestionnaireCommand>
{
    public CreateQuestionnaireCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Questions).NotEmpty();
    }
}

public sealed class SubmitQuestionnaireResponseCommandValidator : AbstractValidator<SubmitQuestionnaireResponseCommand>
{
    public SubmitQuestionnaireResponseCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.VisitId).NotEmpty();
        RuleFor(x => x.QuestionnaireId).NotEmpty();
        RuleFor(x => x.Responses).NotEmpty();
    }
}

public sealed class GetQuestionnairesQueryValidator : AbstractValidator<GetQuestionnairesQuery>
{
    public GetQuestionnairesQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class GetLegalDocumentsQueryValidator : AbstractValidator<GetLegalDocumentsQuery>
{
    public GetLegalDocumentsQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class CreateDeliveryCommandValidator : AbstractValidator<CreateDeliveryCommand>
{
    public CreateDeliveryCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.RecipientUserId).NotEmpty();
        RuleFor(x => x.DeliveryType).NotEmpty();
    }
}

public sealed class ConfirmPickupCommandValidator : AbstractValidator<ConfirmPickupCommand>
{
    public ConfirmPickupCommandValidator()
    {
        RuleFor(x => x.DeliveryId).NotEmpty();
        RuleFor(x => x.PickedUpBy).NotEmpty();
    }
}

public sealed class GetDeliveriesQueryValidator : AbstractValidator<GetDeliveriesQuery>
{
    public GetDeliveriesQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class GetPendingDeliveriesQueryValidator : AbstractValidator<GetPendingDeliveriesQuery>
{
    public GetPendingDeliveriesQueryValidator() => RuleFor(x => x.RecipientUserId).NotEmpty();
}

public sealed class CreateWebhookSubscriptionCommandValidator : AbstractValidator<CreateWebhookSubscriptionCommand>
{
    public CreateWebhookSubscriptionCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Url).NotEmpty().Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .WithMessage("Url must be absolute.");
        RuleFor(x => x.Secret).NotEmpty();
        RuleFor(x => x.Events).NotNull();
        RuleFor(x => x.MaxRetries).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateWebhookSubscriptionCommandValidator : AbstractValidator<UpdateWebhookSubscriptionCommand>
{
    public UpdateWebhookSubscriptionCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.SubscriptionId).NotEmpty();
        RuleFor(x => x.Url).NotEmpty();
        RuleFor(x => x.Events).NotNull();
        RuleFor(x => x.MaxRetries).GreaterThanOrEqualTo(0);
    }
}

public sealed class DeleteWebhookSubscriptionCommandValidator : AbstractValidator<DeleteWebhookSubscriptionCommand>
{
    public DeleteWebhookSubscriptionCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.SubscriptionId).NotEmpty();
    }
}

public sealed class GetWebhookSubscriptionsQueryValidator : AbstractValidator<GetWebhookSubscriptionsQuery>
{
    public GetWebhookSubscriptionsQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class SendBroadcastCommandValidator : AbstractValidator<SendBroadcastCommand>
{
    public SendBroadcastCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty();
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class CreateEscalationRuleCommandValidator : AbstractValidator<CreateEscalationRuleCommand>
{
    public CreateEscalationRuleCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.EscalationDelayMinutes).GreaterThan(0);
    }
}

public sealed class CreateNotificationTemplateCommandValidator : AbstractValidator<CreateNotificationTemplateCommand>
{
    public CreateNotificationTemplateCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty();
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class GetUserNotificationsQueryValidator : AbstractValidator<GetUserNotificationsQuery>
{
    public GetUserNotificationsQueryValidator() => RuleFor(x => x.UserId).NotEmpty();
}

public sealed class GetEscalationRulesQueryValidator : AbstractValidator<GetEscalationRulesQuery>
{
    public GetEscalationRulesQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class GetNotificationTemplatesQueryValidator : AbstractValidator<GetNotificationTemplatesQuery>
{
    public GetNotificationTemplatesQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class GetVisitorTypesQueryValidator : AbstractValidator<GetVisitorTypesQuery>
{
    public GetVisitorTypesQueryValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class CreateVisitorTypeCommandValidator : AbstractValidator<CreateVisitorTypeCommand>
{
    public CreateVisitorTypeCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
    }
}

public sealed class AddWorkflowStepCommandValidator : AbstractValidator<AddWorkflowStepCommand>
{
    public AddWorkflowStepCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.VisitorTypeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
    }
}

public sealed class GetWorkflowStepsQueryValidator : AbstractValidator<GetWorkflowStepsQuery>
{
    public GetWorkflowStepsQueryValidator() => RuleFor(x => x.VisitorTypeId).NotEmpty();
}
