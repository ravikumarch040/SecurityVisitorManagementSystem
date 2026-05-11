using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Admin;
using VMS.Domain.Enums;

namespace VMS.Application.Features.Admin.Commands;

public class ExportTenantDataCommandHandler : IRequestHandler<ExportTenantDataCommand, byte[]>
{
    private readonly IAppDbContext _context;

    public ExportTenantDataCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> Handle(ExportTenantDataCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken);

        var visitors = await _context.Visitors
            .AsNoTracking()
            .Where(v => v.TenantId == request.TenantId)
            .Select(v => new VisitorExportDto(
                v.Id, v.FirstName, v.LastName, v.Email, v.Phone, v.Company,
                v.PhotoPath, v.IdDocumentPath, v.IdNumber, v.CreatedAt))
            .ToListAsync(cancellationToken);

        var visits = await _context.Visits
            .AsNoTracking()
            .Where(v => v.TenantId == request.TenantId)
            .Select(v => new VisitExportDto(
                v.Id, v.VisitorId, v.LocationId, v.VisitorTypeId, v.HostUserId,
                v.Status.ToString(), v.Purpose, v.ExpectedArrival, v.ExpectedDeparture,
                v.CheckInTime, v.CheckOutTime, v.IsPreRegistered, v.CreatedAt))
            .ToListAsync(cancellationToken);

        var documents = await _context.VisitDocuments
            .AsNoTracking()
            .Where(d => d.TenantId == request.TenantId)
            .Select(d => new VisitDocumentExportDto(
                d.Id, d.VisitId, d.DocumentName, d.DocumentPath, d.SignaturePath,
                d.IsSigned, d.SignedAt, d.CreatedAt))
            .ToListAsync(cancellationToken);

        var export = new TenantDataExportDto(
            tenant?.Name ?? "Unknown",
            DateTime.UtcNow,
            visitors,
            visits,
            documents);

        var options = new JsonSerializerOptions { WriteIndented = true };
        return JsonSerializer.SerializeToUtf8Bytes(export, options);
    }
}
