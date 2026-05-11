namespace VMS.Application.DTOs.Tenants;

public record UpdateTenantRequest(
    string Name,
    string? Subdomain,
    string? LogoUrl,
    string? PrimaryColor,
    string? SecondaryColor);
