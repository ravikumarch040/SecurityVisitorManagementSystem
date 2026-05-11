using MediatR;
using VMS.Application.DTOs.Tenants;
using VMS.SharedKernel;

namespace VMS.Application.Features.Tenants.Commands;

public record UpdateTenantCommand(
    Guid TenantId,
    string Name,
    string? Subdomain,
    string? LogoUrl,
    string? PrimaryColor,
    string? SecondaryColor) : IRequest<Result<TenantDto>>;
