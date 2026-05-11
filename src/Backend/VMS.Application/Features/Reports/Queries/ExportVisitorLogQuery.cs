using MediatR;

namespace VMS.Application.Features.Reports.Queries;

public record ExportVisitorLogQuery(
    Guid TenantId,
    DateTime? From,
    DateTime? To,
    Guid? LocationId) : IRequest<byte[]>;
