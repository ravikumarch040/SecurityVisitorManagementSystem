namespace VMS.Application.DTOs.Users;

public record UserDto(
    string Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string? Department,
    string? JobTitle,
    bool IsActive,
    IEnumerable<string> Roles,
    DateTime CreatedAt);
