using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Security;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Security.Commands;

public class CreateWatchlistEntryCommandHandler : IRequestHandler<CreateWatchlistEntryCommand, Result<WatchlistEntryDto>>
{
    private readonly IAppDbContext _context;

    public CreateWatchlistEntryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WatchlistEntryDto>> Handle(CreateWatchlistEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = new WatchlistEntry
        {
            TenantId = request.TenantId,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            IdNumber = request.IdNumber,
            Company = request.Company,
            Reason = request.Reason,
            Notes = request.Notes,
            IsBlocked = request.IsBlocked,
            ExpiresAt = request.ExpiresAt,
            AddedBy = request.AddedBy
        };

        _context.WatchlistEntries.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WatchlistEntryDto(
            entry.Id, entry.FullName, entry.Email, entry.Phone, entry.IdNumber,
            entry.Company, entry.Reason, entry.Notes, entry.IsBlocked,
            entry.IsActive, entry.ExpiresAt, entry.CreatedAt));
    }
}
