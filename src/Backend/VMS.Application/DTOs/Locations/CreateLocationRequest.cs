namespace VMS.Application.DTOs.Locations;

public record CreateLocationRequest(
    string Name,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? ZipCode,
    string? PhoneNumber,
    string? TimeZone,
    string? DefaultLanguage);
