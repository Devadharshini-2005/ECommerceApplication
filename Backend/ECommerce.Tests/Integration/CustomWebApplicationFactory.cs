
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace ECommerce.Tests.Integration;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Data Source=:memory:");
        builder.UseSetting("Jwt:Key", "ThisIsMyTestSecretKeyForJwtTesting123456");
        builder.UseSetting("Jwt:Issuer", "ECommerceTest");
        builder.UseSetting("Jwt:Audience", "ECommerceTestUsers");

        if (_connection.State != System.Data.ConnectionState.Open)
        {
            _connection.Open();
        }

        builder.ConfigureServices(services =>
        {
            // Remove the application's SQL Server registration.
            services.RemoveAll<ECommerceDbContext>();
            services.RemoveAll<DbContextOptions<ECommerceDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<ECommerceDbContext>>();

            // Register SQLite for integration tests.
            services.AddDbContext<ECommerceDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<ECommerceDbContext>();

        context.Database.EnsureCreated();

        return host;
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ECommerceDbContext>();

        await context.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
