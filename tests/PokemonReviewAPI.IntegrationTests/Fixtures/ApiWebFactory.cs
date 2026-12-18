using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PokemonReviewAPI.Data;

namespace PokemonReviewAPI.IntegrationTests.Fixtures;

/// <summary>
/// Boots the real API in memory with the DbContext pointed at the test container.
/// </summary>
public sealed class ApiWebFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public ApiWebFactory(string connectionString)
    {
        if (connectionString.Contains("neon.tech", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Integration tests must never point at the Neon production database.");
        }

        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Development keeps HTTPS redirection off, which would turn test requests into redirects.
        builder.UseEnvironment("Development");

        builder.ConfigureTestServices(services =>
        {
            // Replace whatever Program.cs registered with a DbContext bound to the container.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(_connectionString));
        });
    }
}
