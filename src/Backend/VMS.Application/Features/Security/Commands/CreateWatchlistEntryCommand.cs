using MediatR;
using VMS.Application.DTOs.Security;
using VMS.SharedKernel;

namespace VMS.Application.Features.Security.Commands;

public record CreateWatchlistEntryCommand(
    Guid TenantId,
    string AddedBy,
    string FullName,
    string? Email,
    string? Phone,
    string? IdNumber,
    string? Company,
    string Reason,
    string? Notes,
    bool IsBlocked,
    DateTime? ExpiresAt) : IRequest<Result<WatchlistEntryDto>>;
