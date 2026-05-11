namespace VMS.Application.DTOs.Visitors;

public record VisitorDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string? Email,
    string? Phone,
    string? Company,
    string? PhotoUrl);
