using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Visits;

public record VisitDto(
    Guid Id,
    Guid VisitorId,
    string VisitorName,
    string? VisitorCompany,
    string? VisitorPhotoUrl,
    Guid LocationId,
    string LocationName,
    string VisitorTypeName,
    string? HostName,
    VisitStatus Status,
    string? Purpose,
    DateTime? ExpectedArrival,
    DateTime? CheckInTime,
    DateTime? CheckOutTime);
