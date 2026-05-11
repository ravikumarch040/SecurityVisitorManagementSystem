namespace VMS.Application.DTOs.Admin;

public record TenantDataExportDto(
    string TenantName,
    DateTime ExportedAt,
    List<VisitorExportDto> Visitors,
    List<VisitExportDto> Visits,
    List<VisitDocumentExportDto> Documents);

public record VisitorExportDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    string? Company,
    string? PhotoPath,
    string? IdDocumentPath,
    string? IdNumber,
    DateTime CreatedAt);

public record VisitExportDto(
    Guid Id,
    Guid VisitorId,
    Guid LocationId,
    Guid VisitorTypeId,
    string? HostUserId,
    string Status,
    string? Purpose,
    DateTime? ExpectedArrival,
    DateTime? ExpectedDeparture,
    DateTime? CheckInTime,
    DateTime? CheckOutTime,
    bool IsPreRegistered,
    DateTime CreatedAt);

public record VisitDocumentExportDto(
    Guid Id,
    Guid VisitId,
    string DocumentName,
    string? DocumentPath,
    string? SignaturePath,
    bool IsSigned,
    DateTime? SignedAt,
    DateTime CreatedAt);
