using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Reports;

public record VisitorLogDto(
    Guid VisitId, string VisitorName, string? VisitorCompany,
    string LocationName, string VisitorTypeName, string? HostName,
    VisitStatus Status, DateTime? CheckInTime, DateTime? CheckOutTime,
    string? Purpose);
