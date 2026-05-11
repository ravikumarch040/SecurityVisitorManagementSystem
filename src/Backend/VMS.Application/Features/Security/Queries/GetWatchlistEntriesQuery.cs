using MediatR;
using VMS.Application.DTOs.Security;

namespace VMS.Application.Features.Security.Queries;

public record GetWatchlistEntriesQuery(Guid TenantId) : IRequest<List<WatchlistEntryDto>>;
