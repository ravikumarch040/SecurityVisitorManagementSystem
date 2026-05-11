using MediatR;

namespace VMS.Application.Features.Admin.Commands;

public record ExportTenantDataCommand(Guid TenantId) : IRequest<byte[]>;
