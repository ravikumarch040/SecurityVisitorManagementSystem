using MediatR;
using VMS.Application.DTOs.Admin;

namespace VMS.Application.Features.Admin.Queries;

public record GetDataRetentionPolicyQuery(Guid TenantId) : IRequest<DataRetentionPolicyDto?>;
