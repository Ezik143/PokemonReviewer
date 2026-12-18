using Microsoft.Extensions.DependencyInjection;
using PokemonReviewAPI.Data;

namespace PokemonReviewAPI.IntegrationTests.Fixtures;

/// <summary>
/// Base class for tests that share the PostgreSQL container. Truncates the database
/// before every test so tests are isolated from each other regardless of order.
/// </summary>
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected IntegrationTestBase(PostgresFixture fixture)
    {
        Fixture = fixture;
    }

    protected PostgresFixture Fixture { get; }

    public async Task InitializeAsync()
    {
        using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await DatabaseReset.TruncateAllTablesAsync(context);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    protected IServiceScope CreateScope() => Fixture.Factory.Services.CreateScope();
}

[CollectionDefinition(Name)]
public sealed class IntegrationCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "Integration";
}
