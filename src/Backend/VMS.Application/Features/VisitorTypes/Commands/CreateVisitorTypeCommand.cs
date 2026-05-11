using MediatR;
using VMS.Application.DTOs.VisitorTypes;
using VMS.SharedKernel;

namespace VMS.Application.Features.VisitorTypes.Commands;

public record CreateVisitorTypeCommand(
    Guid TenantId,
    Guid LocationId,
    string Name,
    string? Description,
    int SortOrder) : IRequest<Result<VisitorTypeDto>>;
