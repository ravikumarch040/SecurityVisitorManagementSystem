using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;

namespace VMS.Application.Features.Reports.Queries;

public class ExportVisitorLogQueryHandler : IRequestHandler<ExportVisitorLogQuery, byte[]>
{
    private readonly IAppDbContext _context;

    public ExportVisitorLogQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> Handle(ExportVisitorLogQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Visits
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Location)
            .Include(v => v.VisitorType)
            .Include(v => v.Host)
            .Where(v => v.TenantId == request.TenantId);

        if (request.LocationId.HasValue)
            query = query.Where(v => v.LocationId == request.LocationId.Value);

        if (request.From.HasValue)
            query = query.Where(v => v.CreatedAt >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(v => v.CreatedAt <= request.To.Value);

        var visits = await query
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new
            {
                VisitorName = v.Visitor.FirstName + " " + v.Visitor.LastName,
                v.Visitor.Company,
                Location = v.Location.Name,
                VisitorType = v.VisitorType.Name,
                Host = v.Host != null ? v.Host.FirstName + " " + v.Host.LastName : "",
                v.Status,
                v.CheckInTime,
                v.CheckOutTime,
                v.Purpose
            })
            .ToListAsync(cancellationToken);

        var sb = new StringBuilder();
        sb.AppendLine("Visitor Name,Company,Location,Visitor Type,Host,Status,Check-In,Check-Out,Purpose");

        foreach (var v in visits)
        {
            sb.AppendLine(string.Join(",",
                Escape(v.VisitorName),
                Escape(v.Company),
                Escape(v.Location),
                Escape(v.VisitorType),
                Escape(v.Host),
                v.Status,
                v.CheckInTime?.ToString("yyyy-MM-dd HH:mm"),
                v.CheckOutTime?.ToString("yyyy-MM-dd HH:mm"),
                Escape(v.Purpose)));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
