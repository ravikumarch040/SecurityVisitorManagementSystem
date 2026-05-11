using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Security.Commands;

public record ResolveAlertCommand(Guid AlertId, string ResolvedBy, string? Notes) : IRequest<Result>;
