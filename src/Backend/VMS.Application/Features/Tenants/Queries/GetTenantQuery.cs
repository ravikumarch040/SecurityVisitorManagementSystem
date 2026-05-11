using MediatR;
using VMS.Application.DTOs.Tenants;
using VMS.SharedKernel;

namespace VMS.Application.Features.Tenants.Queries;

public record GetTenantQuery(Guid TenantId) : IRequest<Result<TenantDto>>;
