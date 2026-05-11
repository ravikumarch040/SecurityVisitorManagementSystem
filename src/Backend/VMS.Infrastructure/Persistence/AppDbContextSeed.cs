using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VMS.Domain.Entities;
using VMS.Domain.Enums;

namespace VMS.Infrastructure.Persistence;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger logger)
    {
        // Seed roles
        string[] roles = { AppRole.SystemAdmin, AppRole.TenantAdmin, AppRole.Receptionist, AppRole.Security, AppRole.Host };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role {Role}", role);
            }
        }

        // Seed demo tenant and admin
        if (!await context.Tenants.AnyAsync())
        {
            var tenant = new Tenant
            {
                Name = "Demo Organization",
                IsActive = true
            };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync();

            var adminEmail = "admin@vms.local";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Admin",
                    TenantId = tenant.Id,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(admin, "Admin@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRolesAsync(admin, new[] { AppRole.SystemAdmin, AppRole.TenantAdmin });
                    logger.LogInformation("Created demo admin user {Email}", adminEmail);
                }
            }

            // Seed default location
            var location = new Location
            {
                TenantId = tenant.Id,
                Name = "Main Office",
                Address = "123 Business Ave",
                City = "Tech City",
                Country = "US",
                TimeZone = "America/New_York",
                IsActive = true
            };
            context.Locations.Add(location);

            // Seed default visitor types
            var visitorTypes = new[]
            {
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "Guest", SortOrder = 1 },
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "Contractor", SortOrder = 2 },
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "Vendor", SortOrder = 3 },
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "Interviewee", SortOrder = 4 },
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "VIP", SortOrder = 5 },
                new VisitorType { TenantId = tenant.Id, LocationId = location.Id, Name = "Delivery", SortOrder = 6 }
            };
            context.VisitorTypes.AddRange(visitorTypes);

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded demo tenant, location, and visitor types");
        }
    }
}
