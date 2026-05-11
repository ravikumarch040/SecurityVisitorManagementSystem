using MediatR;
using VMS.Application.DTOs.Admin;
using VMS.SharedKernel;

namespace VMS.Application.Features.Admin.Commands;

public record ImportLocationConfigCommand(
    Guid TenantId,
    Guid LocationId,
    ConfigExportDto Config) : IRequest<Result>;
