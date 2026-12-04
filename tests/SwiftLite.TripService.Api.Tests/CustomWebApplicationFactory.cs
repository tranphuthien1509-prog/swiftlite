
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SwiftLite.TripService.Infrastructure.Persistence;

namespace SwiftLite.TripService.Api.Tests;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            // Remove the original database configuration.
            services.RemoveAll<TripDbContext>();
            services.RemoveAll<DbContextOptions<TripDbContext>>();

            // Configure a separate database for integration tests.
            services.AddDbContext<TripDbContext>(options =>
                options.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;" +
                    "Database=SwiftLite_TripDb_Test;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;"
                )
            );
        });
    }
}
