using MediatR;
using VMS.Application.DTOs.Admin;

namespace VMS.Application.Features.Admin.Queries;

public record ExportLocationConfigQuery(
    Guid TenantId,
    Guid LocationId) : IRequest<ConfigExportDto>;
