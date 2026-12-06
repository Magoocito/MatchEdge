using MatchEdge.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace MatchEdge.UnitTests;

public class FmStoreRegistrationTests
{
    [Fact]
    public async Task AddFmStores_ResolvedStores_UseConfiguredConnectionString()
    {
        var path = Path.Combine(Path.GetTempPath(), $"matchedge-fm-{Guid.NewGuid():N}.db");
        var connectionString = $"Data Source={path}";

        try
        {
            var services = new ServiceCollection();
            services.AddFmStores(connectionString);

            await using var provider = services.BuildServiceProvider();
            var snapshots = provider.GetRequiredService<FmSnapshotStore>();
            var outcomes = provider.GetRequiredService<FmOutcomeStore>();

            await snapshots.EnsureSchemaAsync();
            await outcomes.EnsureSchemaAsync();

            await using var conn = new SqliteConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT name FROM sqlite_master
                WHERE type = 'table' AND name IN ('fm_snapshot', 'fm_outcome')
                ORDER BY name;
                """;

            var names = new List<string>();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                names.Add(reader.GetString(0));

            Assert.Equal(new[] { "fm_outcome", "fm_snapshot" }, names);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
