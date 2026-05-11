using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VMS.Application.Common.Interfaces;
using VMS.API;

namespace VMS.IntegrationTests.Fixtures;

public sealed class VmsApiFactory : WebApplicationFactory<Program>, IAsyncDisposable
{
    private readonly string _postgresConnectionString;
    private readonly string _redisConnectionString;

    public VmsApiFactory(string postgresConnectionString, string redisConnectionString)
    {
        _postgresConnectionString = postgresConnectionString;
        _redisConnectionString = redisConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _postgresConnectionString,
                ["ConnectionStrings:Redis"] = _redisConnectionString,
                ["Jwt:Secret"] = "IntegrationTestJwtSecretKeyMustBe32Chars!!",
                ["Jwt:Issuer"] = "VMS",
                ["Jwt:Audience"] = "VMS-Client",
                ["Email:SmtpHost"] = "127.0.0.1",
                ["Email:SmtpPort"] = "2525",
                ["FileStorage:BasePath"] = Path.Combine(Path.GetTempPath(), "vms-int-tests", Guid.NewGuid().ToString("N")),
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll(typeof(IEmailService));
            services.AddSingleton<IEmailService, NoOpEmailService>();
        });
    }

    private sealed class NoOpEmailService : IEmailService
    {
        public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task SendEmailAsync(IEnumerable<string> to, string subject, string body, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
