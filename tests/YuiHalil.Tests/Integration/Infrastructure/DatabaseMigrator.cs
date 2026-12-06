using System.Text.RegularExpressions;
using Npgsql;

namespace YuiHalil.Tests.Integration.Infrastructure;

/// <summary>
/// Applies the Flyway scripts in db/sql to the test database in version order (V1, V2, ...),
/// so tests run against exactly the same schema as docker compose.
/// </summary>
internal static partial class DatabaseMigrator
{
    public static async Task ApplyAsync(string connectionString)
    {
        var scripts = Directory.GetFiles(FindSqlDirectory(), "V*__*.sql")
            .Select(filePath => new { FilePath = filePath, Version = ParseVersion(filePath) })
            .OrderBy(script => script.Version)
            .ToList();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        foreach (var script in scripts)
        {
            await using var command = new NpgsqlCommand(await File.ReadAllTextAsync(script.FilePath), connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    private static int ParseVersion(string filePath)
    {
        var match = VersionPattern().Match(Path.GetFileName(filePath));
        return match.Success
            ? int.Parse(match.Groups[1].Value)
            : throw new InvalidOperationException($"Invalid migration file name: {filePath}");
    }

    private static string FindSqlDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "db", "sql");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("db/sql directory was not found above the test output directory.");
    }

    [GeneratedRegex(@"^V(\d+)__.+\.sql$")]
    private static partial Regex VersionPattern();
}
