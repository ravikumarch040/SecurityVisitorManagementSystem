using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Tenants;
using VMS.SharedKernel;

namespace VMS.Application.Features.Tenants.Commands;

public class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand, Result<TenantDto>>
{
    private readonly IAppDbContext _context;

    public UpdateTenantCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TenantDto>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken);
        if (tenant == null)
            return Result.Failure<TenantDto>("Tenant not found.");

        tenant.Name = request.Name;
        tenant.Subdomain = request.Subdomain;
        tenant.LogoUrl = request.LogoUrl;
        tenant.PrimaryColor = request.PrimaryColor;
        tenant.SecondaryColor = request.SecondaryColor;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new TenantDto(
            tenant.Id, tenant.Name, tenant.Subdomain,
            tenant.LogoUrl, tenant.PrimaryColor, tenant.SecondaryColor,
            tenant.IsActive));
    }
}
