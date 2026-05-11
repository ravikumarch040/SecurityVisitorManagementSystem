namespace VMS.Application.DTOs.Users;

public record UpdateUserRequest(
    string FirstName,
    string LastName,
    string? Department,
    string? JobTitle,
    bool IsActive,
    List<string> Roles);
