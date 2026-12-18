using Microsoft.EntityFrameworkCore;
using PokemonReviewAPI.Data;

namespace PokemonReviewAPI.IntegrationTests.Fixtures;

internal static class DatabaseReset
{
    /// <summary>
    /// Empties every application table and restarts identity sequences so each test
    /// starts from the same state. The EF migrations history table is kept.
    /// </summary>
    public static async Task TruncateAllTablesAsync(ApplicationDbContext context)
    {
        var tables = await context.Database
            .SqlQueryRaw<string>(
                """
                SELECT tablename AS "Value"
                FROM pg_tables
                WHERE schemaname = 'public'
                  AND tablename <> '__EFMigrationsHistory'
                """)
            .ToListAsync();

        if (tables.Count == 0)
        {
            return;
        }

        var tableList = string.Join(", ", tables.Select(t => $"\"{t}\""));
#pragma warning disable EF1002 // Table names come from pg_tables, not from user input; identifiers cannot be parameterized.
        await context.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE {tableList} RESTART IDENTITY CASCADE");
#pragma warning restore EF1002
    }
}
