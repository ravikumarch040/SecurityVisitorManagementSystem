using System.Net.Http.Headers;
using System.Text;
using Hangfire.Dashboard;

namespace VMS.API.Infrastructure;

/// <summary>
/// Development: allow dashboard. Production: HTTP Basic when Hangfire:Dashboard:User and Password are set; otherwise deny.
/// </summary>
public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var http = context.GetHttpContext();
        var env = http.RequestServices.GetRequiredService<IWebHostEnvironment>();
        if (env.IsDevelopment())
            return true;

        var cfg = http.RequestServices.GetRequiredService<IConfiguration>();
        var user = cfg["Hangfire:Dashboard:User"];
        var pass = cfg["Hangfire:Dashboard:Password"];
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            return false;

        if (!AuthenticationHeaderValue.TryParse(http.Request.Headers.Authorization, out var auth) ||
            !"Basic".Equals(auth.Scheme, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrEmpty(auth.Parameter))
            return false;

        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(auth.Parameter));
            var idx = decoded.IndexOf(':', StringComparison.Ordinal);
            if (idx <= 0) return false;
            var u = decoded[..idx];
            var p = decoded[(idx + 1)..];
            return u == user && p == pass;
        }
        catch
        {
            return false;
        }
    }
}
