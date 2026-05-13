using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace VMS.Infrastructure.Identity;

/// <summary>
/// Single source of truth for resolving the symmetric JWT signing key from configuration.
/// Used by token issuance (see <see cref="TokenService"/>) and by API JWT bearer validation
/// so integration tests and environment-specific overrides stay in sync.
/// </summary>
public static class JwtSecretResolver
{
    public static string Resolve(IConfiguration configuration, IHostEnvironment environment)
    {
        var secret = configuration["Jwt:Secret"] ?? "";
        if (!string.IsNullOrWhiteSpace(secret))
            return secret;

        if (environment.IsProduction())
            throw new InvalidOperationException(
                "Jwt:Secret must be configured for Production (e.g. environment variable Jwt__Secret).");

        return "DevelopmentJwtSecretKeyAtLeast32CharactersLong!!";
    }
}
