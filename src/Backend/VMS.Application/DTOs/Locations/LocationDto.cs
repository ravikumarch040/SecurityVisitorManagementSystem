namespace VMS.Application.DTOs.Locations;

public record LocationDto(
    Guid Id,
    string Name,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? ZipCode,
    string? PhoneNumber,
    string? TimeZone,
    bool IsActive,
    string? DefaultLanguage,
    int EntryPointCount);
