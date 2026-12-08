using Ecom.API;
using Ecom.Core.Interfaces.Providers;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Ecom.Tests.Infrastructure
{
    public class EcomApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private const string ConnectionString =
            "Data Source=.;Database=Ecom_API_Tests;Integrated Security=True;Trust Server Certificate=True";

        public FakeEmailService Emails { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:DefaultConnection",
                Environment.GetEnvironmentVariable("ECOM_TEST_DB") ?? ConnectionString);
            builder.UseSetting("RateLimiting:AuthPermitLimit", "1000");
            builder.UseSetting("SeedDemoData", "false");
            builder.UseSetting("Jwt:Key", "integration-tests-signing-key-1234567890");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailService>();
                services.AddSingleton<IEmailService>(Emails);
            });
        }

        public async Task InitializeAsync()
        {
            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await context.Database.EnsureDeletedAsync();
            }

            await DbInitializer.InitializeAsync(Services);
        }

        Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;
    }

    [CollectionDefinition(Name)]
    public class ApiCollection : ICollectionFixture<EcomApiFactory>
    {
        public const string Name = "api";
    }
}
