namespace VMS.Application.DTOs.Users;

public record CreateUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Department,
    string? JobTitle,
    List<string> Roles);
