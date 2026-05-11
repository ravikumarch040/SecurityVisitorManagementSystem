namespace VMS.Application.DTOs.Tenants;

public record TenantDto(
    Guid Id,
    string Name,
    string? Subdomain,
    string? LogoUrl,
    string? PrimaryColor,
    string? SecondaryColor,
    bool IsActive);
