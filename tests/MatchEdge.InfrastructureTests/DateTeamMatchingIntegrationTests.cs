using System.Text.RegularExpressions;
using MatchEdge.Infrastructure.Data;
using MatchEdge.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MatchEdge.InfrastructureTests;

public class DateTeamMatchingIntegrationTests
{
    private MatchEdgeDbContext CreateRealDatabaseContext()
    {
        // Named shared in-memory DB + OpenConnection keeps the store alive for this context.
        var options = new DbContextOptionsBuilder<MatchEdgeDbContext>()
            .UseSqlite($"Data Source=file:DateTeamMatching_{Guid.NewGuid():N}?mode=memory&cache=shared")
            .Options;

        var context = new MatchEdgeDbContext(options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
        SeedHistoricalOdds(context);
        return context;
    }

    private static void SeedHistoricalOdds(MatchEdgeDbContext context)
    {
        var createdAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        context.HistoricalOdds.AddRange(
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1001,
                MatchDate = new DateTime(2025, 2, 8),
                TournamentId = 1,
                Round = 1,
                HomeTeamId = 101,
                HomeTeamName = "Alianza Lima",
                AwayTeamId = 102,
                AwayTeamName = "Real Garcilaso",
                HomeWinOdds = 1.85,
                DrawOdds = 3.40,
                AwayWinOdds = 4.20,
                CreatedAt = createdAt
            },
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1002,
                MatchDate = new DateTime(2025, 2, 9),
                TournamentId = 1,
                Round = 1,
                HomeTeamId = 103,
                HomeTeamName = "Alianza Universidad",
                AwayTeamId = 104,
                AwayTeamName = "Sporting Cristal",
                HomeWinOdds = 3.10,
                DrawOdds = 3.25,
                AwayWinOdds = 2.20,
                CreatedAt = createdAt
            },
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1003,
                MatchDate = new DateTime(2023, 10, 8),
                TournamentId = 1,
                Round = 12,
                HomeTeamId = 105,
                HomeTeamName = "Atlético Grau",
                AwayTeamId = 106,
                AwayTeamName = "Alianza Atlético",
                HomeWinOdds = 2.40,
                DrawOdds = 3.10,
                AwayWinOdds = 2.90,
                CreatedAt = createdAt
            },
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1004,
                MatchDate = new DateTime(2023, 10, 8),
                TournamentId = 1,
                Round = 12,
                HomeTeamId = 107,
                HomeTeamName = "ADT",
                AwayTeamId = 108,
                AwayTeamName = "Unión Comercio",
                HomeWinOdds = 2.05,
                DrawOdds = 3.20,
                AwayWinOdds = 3.50,
                CreatedAt = createdAt
            },
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1005,
                MatchDate = new DateTime(2023, 10, 8),
                TournamentId = 1,
                Round = 12,
                HomeTeamId = 109,
                HomeTeamName = "Melgar",
                AwayTeamId = 110,
                AwayTeamName = "Cienciano",
                HomeWinOdds = 1.95,
                DrawOdds = 3.30,
                AwayWinOdds = 3.80,
                CreatedAt = createdAt
            },
            new HistoricalOddsEntity
            {
                Source = "FootyStats",
                SourceMatchId = 1006,
                MatchDate = new DateTime(2024, 1, 28),
                TournamentId = 1,
                Round = 1,
                HomeTeamId = 101,
                HomeTeamName = "Alianza Lima",
                AwayTeamId = 111,
                AwayTeamName = "César Vallejo",
                HomeWinOdds = 1.70,
                DrawOdds = 3.60,
                AwayWinOdds = 4.80,
                CreatedAt = createdAt
            });
        context.SaveChanges();
    }

    private static string NormalizeTeamName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return string.Empty;
        var normalized = name.ToLowerInvariant().Trim();
        normalized = normalized
            .Replace("á", "a").Replace("é", "e").Replace("í", "i")
            .Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n");
        normalized = Regex.Replace(normalized, @"\s+", " ");
        return normalized;
    }

    [Fact]
    public void Matching_AlianzaLimaVsRealGarcilaso_FindsOdds()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2025, 2, 8);
        var normalizedHome = NormalizeTeamName("Alianza Lima");
        var normalizedAway = NormalizeTeamName("Real Garcilaso");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.NotNull(candidate);
        Assert.Equal("Alianza Lima", candidate.HomeTeamName);
        Assert.Equal("Real Garcilaso", candidate.AwayTeamName);
        Assert.True(candidate.HomeWinOdds > 0);
        Assert.True(candidate.DrawOdds > 0);
        Assert.True(candidate.AwayWinOdds > 0);
    }

    [Fact]
    public void Matching_AlianzaUniversidadVsSportingCristal_FindsOdds()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2025, 2, 9);
        var normalizedHome = NormalizeTeamName("Alianza Universidad");
        var normalizedAway = NormalizeTeamName("Sporting Cristal");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.NotNull(candidate);
        Assert.Equal("Alianza Universidad", candidate.HomeTeamName);
        Assert.Equal("Sporting Cristal", candidate.AwayTeamName);
    }

    [Fact]
    public void Matching_AccentedNames_FindsOdds()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2023, 10, 8);
        var normalizedHome = NormalizeTeamName("Atlético Grau");
        var normalizedAway = NormalizeTeamName("Alianza Atlético");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.NotNull(candidate);
        Assert.Equal("Atlético Grau", candidate.HomeTeamName);
        Assert.Equal("Alianza Atlético", candidate.AwayTeamName);
    }

    [Fact]
    public void Matching_NonexistentTeam_ReturnsNull()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2025, 6, 15);
        var normalizedHome = NormalizeTeamName("Nonexistent FC");
        var normalizedAway = NormalizeTeamName("Fake United");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.Null(candidate);
    }

    [Fact]
    public void Matching_WrongDate_ReturnsNull()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2025, 2, 8);
        var normalizedHome = NormalizeTeamName("Sporting Cristal");
        var normalizedAway = NormalizeTeamName("Alianza Lima");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.Null(candidate);
    }

    [Fact]
    public void Matching_CalculatesProbabilitiesCorrectly()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2023, 10, 8);
        var normalizedHome = NormalizeTeamName("ADT");
        var normalizedAway = NormalizeTeamName("Unión Comercio");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.NotNull(candidate);

        var implHome = candidate.HomeWinOdds > 0 ? 1.0 / candidate.HomeWinOdds : 0;
        var implDraw = candidate.DrawOdds > 0 ? 1.0 / candidate.DrawOdds : 0;
        var implAway = candidate.AwayWinOdds > 0 ? 1.0 / candidate.AwayWinOdds : 0;
        var totalImplied = implHome + implDraw + implAway;

        Assert.True(totalImplied > 0);

        var homeProb = implHome / totalImplied;
        var drawProb = implDraw / totalImplied;
        var awayProb = implAway / totalImplied;

        Assert.True(homeProb > 0 && homeProb < 1);
        Assert.True(drawProb > 0 && drawProb < 1);
        Assert.True(awayProb > 0 && awayProb < 1);
        Assert.InRange(homeProb + drawProb + awayProb, 0.99, 1.01);
    }

    [Fact]
    public void Matching_MultipleMatchesOnSameDate_FindsAll()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2023, 10, 8);
        var matchesOnDate = allOdds.Where(o => o.MatchDate.Date == matchDate.Date).ToList();

        Assert.True(matchesOnDate.Count >= 2, $"Expected at least 2 matches on {matchDate:yyyy-MM-dd}, found {matchesOnDate.Count}");

        foreach (var match in matchesOnDate)
        {
            var normalizedHome = NormalizeTeamName(match.HomeTeamName);
            var normalizedAway = NormalizeTeamName(match.AwayTeamName);

            var found = allOdds.FirstOrDefault(o =>
                o.MatchDate.Date == matchDate.Date &&
                NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
                NormalizeTeamName(o.AwayTeamName) == normalizedAway);

            Assert.NotNull(found);
            Assert.Equal(match.SourceMatchId, found.SourceMatchId);
        }
    }

    [Fact]
    public void Matching_2024Season_WorksCorrectly()
    {
        using var context = CreateRealDatabaseContext();
        var allOdds = context.HistoricalOdds.AsNoTracking().ToList();

        var matchDate = new DateTime(2024, 1, 28);
        var normalizedHome = NormalizeTeamName("Alianza Lima");
        var normalizedAway = NormalizeTeamName("César Vallejo");

        var candidate = allOdds.FirstOrDefault(o =>
            o.MatchDate.Date == matchDate.Date &&
            NormalizeTeamName(o.HomeTeamName) == normalizedHome &&
            NormalizeTeamName(o.AwayTeamName) == normalizedAway);

        Assert.NotNull(candidate);
        Assert.Equal("Alianza Lima", candidate.HomeTeamName);
        Assert.Equal("César Vallejo", candidate.AwayTeamName);
    }
}
