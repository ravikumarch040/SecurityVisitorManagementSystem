using FluentValidation;
using VMS.Application.Features.Visits.Commands;
using VMS.Application.Features.Visits.Queries;

namespace VMS.Application.Validation;

public sealed class WalkInCheckInCommandValidator : AbstractValidator<WalkInCheckInCommand>
{
    public WalkInCheckInCommandValidator()
    {
        RuleFor(x => x.VisitorFirstName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VisitorLastName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.VisitorTypeId).NotEmpty();
        RuleFor(x => x.VisitorEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.VisitorEmail));
    }
}

public sealed class CreateVisitInvitationCommandValidator : AbstractValidator<CreateVisitInvitationCommand>
{
    public CreateVisitInvitationCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.HostUserId).NotEmpty();
        RuleFor(x => x.VisitorFirstName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VisitorLastName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.VisitorTypeId).NotEmpty();
        RuleFor(x => x.ExpectedArrival).NotEmpty();
    }
}

public sealed class PreRegisterCommandValidator : AbstractValidator<PreRegisterCommand>
{
    public PreRegisterCommandValidator()
    {
        RuleFor(x => x.InvitationToken).NotEmpty();
    }
}

public sealed class QrCheckInCommandValidator : AbstractValidator<QrCheckInCommand>
{
    public QrCheckInCommandValidator()
    {
        RuleFor(x => x.QrContent).NotEmpty();
    }
}

public sealed class CheckOutCommandValidator : AbstractValidator<CheckOutCommand>
{
    public CheckOutCommandValidator()
    {
        RuleFor(x => x.VisitId).NotEmpty();
    }
}

public sealed class GetVisitByTokenQueryValidator : AbstractValidator<GetVisitByTokenQuery>
{
    public GetVisitByTokenQueryValidator()
    {
        RuleFor(x => x.InvitationToken).NotEmpty();
    }
}

public sealed class GetCurrentVisitorsQueryValidator : AbstractValidator<GetCurrentVisitorsQuery>
{
    public GetCurrentVisitorsQueryValidator()
    {
        // LocationId optional
    }
}

public sealed class UploadVisitorPhotoCommandValidator : AbstractValidator<UploadVisitorPhotoCommand>
{
    public UploadVisitorPhotoCommandValidator()
    {
        RuleFor(x => x.VisitId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.PhotoStream).NotNull();
    }
}
