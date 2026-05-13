using FluentValidation;
using VMS.Application.Features.Admin.Commands;
using VMS.Application.Features.Admin.Queries;
using VMS.Application.Features.Dashboard.Queries;
using VMS.Application.Features.Locations.Commands;
using VMS.Application.Features.Locations.Queries;
using VMS.Application.Features.Tenants.Commands;
using VMS.Application.Features.Tenants.Queries;
using VMS.Application.Features.Users.Commands;
using VMS.Application.Features.Users.Queries;

namespace VMS.Application.Validation;

public sealed class ExportTenantDataCommandValidator : AbstractValidator<ExportTenantDataCommand>
{
    public ExportTenantDataCommandValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class GetDataRetentionPolicyQueryValidator : AbstractValidator<GetDataRetentionPolicyQuery>
{
    public GetDataRetentionPolicyQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class ExportLocationConfigQueryValidator : AbstractValidator<ExportLocationConfigQuery>
{
    public ExportLocationConfigQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
    }
}

public sealed class UpdateDataRetentionPolicyCommandValidator : AbstractValidator<UpdateDataRetentionPolicyCommand>
{
    public UpdateDataRetentionPolicyCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.VisitorDataRetentionDays).GreaterThan(0);
        RuleFor(x => x.AuditLogRetentionDays).GreaterThan(0);
        RuleFor(x => x.NotificationRetentionDays).GreaterThan(0);
    }
}

public sealed class ImportLocationConfigCommandValidator : AbstractValidator<ImportLocationConfigCommand>
{
    public ImportLocationConfigCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Config).NotNull();
    }
}

public sealed class GetAuditLogsQueryValidator : AbstractValidator<GetAuditLogsQuery>
{
    public GetAuditLogsQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 500);
    }
}

public sealed class GetLocationsQueryValidator : AbstractValidator<GetLocationsQuery>
{
    public GetLocationsQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class CreateLocationCommandValidator : AbstractValidator<CreateLocationCommand>
{
    public CreateLocationCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
    }
}

public sealed class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationCommandValidator()
    {
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
    }
}

public sealed class DeleteLocationCommandValidator : AbstractValidator<DeleteLocationCommand>
{
    public DeleteLocationCommandValidator() => RuleFor(x => x.LocationId).NotEmpty();
}

public sealed class GetTenantQueryValidator : AbstractValidator<GetTenantQuery>
{
    public GetTenantQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
    }
}

public sealed class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Roles).NotNull();
    }
}

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Roles).NotNull();
    }
}

public sealed class GetDashboardSummaryQueryValidator : AbstractValidator<GetDashboardSummaryQuery>
{
    public GetDashboardSummaryQueryValidator() => RuleFor(x => x.TenantId).NotEmpty();
}
