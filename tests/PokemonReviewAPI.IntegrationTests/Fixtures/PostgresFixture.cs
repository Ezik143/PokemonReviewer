using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;
using Testcontainers.PostgreSql;

namespace PokemonReviewAPI.IntegrationTests.Fixtures;

/// <summary>
/// Starts one throwaway PostgreSQL container for the whole test run and hosts the
/// in-memory API wired to it. A xUnit collection fixture: shared by every test class
/// in the "Integration" collection, disposed when the run ends.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16-alpine")
        .Build();

    public ApiWebFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var connectionString = _container.GetConnectionString();

        // Program.cs reads this during service registration; the factory still
        // replaces the DbContext registration so this value can never leak outside.
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connectionString);

        Factory = new ApiWebFactory(connectionString);

        // Force the host to build, then create the schema from the real migrations.
        _ = Factory.CreateClient();
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _container.DisposeAsync();
    }
}
