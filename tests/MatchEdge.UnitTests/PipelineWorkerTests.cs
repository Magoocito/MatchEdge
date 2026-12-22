using System.Collections.Concurrent;
using MatchEdge.Application.Services;
using MatchEdge.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MatchEdge.UnitTests;

public class PipelineWorkerTests
{
    private const string EnabledKey = "Pipeline:LegacyWorker:Enabled";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    // Inside the 10:00-22:00 UTC window, so only the flag can explain a skipped run.
    private static readonly DateTimeOffset InsideWindow =
        new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Worker_SettingAbsent_DoesNotRunPipelineAndLogsNotSet()
    {
        await AssertDisabledAsync(new Dictionary<string, string?>(), "(not set)");
    }

    [Theory]
    [InlineData("false")]
    [InlineData("False")]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("yes")]
    public async Task Worker_SettingIsNotTrue_DoesNotRunPipelineAndLogsValue(string value)
    {
        await AssertDisabledAsync(
            new Dictionary<string, string?> { [EnabledKey] = value },
            $"{EnabledKey}='{value}'");
    }

    [Theory]
    [InlineData("true")]
    [InlineData("True")]
    [InlineData("TRUE")]
    public async Task Worker_SettingIsTrue_RunsPipelineWithExpectedArguments(string value)
    {
        var orchestrator = new FakeOrchestratorService();
        var logger = new RecordingLogger();
        await using var provider = BuildProvider(orchestrator);
        using var worker = CreateWorker(
            provider, new Dictionary<string, string?> { [EnabledKey] = value }, logger);

        await worker.StartAsync(CancellationToken.None);
        try
        {
            var call = await orchestrator.FirstCall.WaitAsync(Timeout);

            Assert.Equal(new PipelineCall(null, 50, 10, 30), call);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }

        Assert.Equal(1, orchestrator.CallCount);
        Assert.Contains(logger.Messages, m => m.StartsWith("PipelineWorker started."));
        Assert.DoesNotContain(logger.Messages, m => m.StartsWith("PipelineWorker disabled"));
    }

    private static async Task AssertDisabledAsync(
        Dictionary<string, string?> settings, string expectedInLog)
    {
        var orchestrator = new FakeOrchestratorService();
        var logger = new RecordingLogger();
        await using var provider = BuildProvider(orchestrator);
        using var worker = CreateWorker(provider, settings, logger);

        await worker.StartAsync(CancellationToken.None);
        try
        {
            // A disabled worker finishes on its own; an enabled one either calls the fake or keeps looping.
            var finished = await Task
                .WhenAny(worker.ExecuteTask!, orchestrator.FirstCall)
                .WaitAsync(Timeout);

            Assert.Same(worker.ExecuteTask, finished);
            await finished;
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }

        Assert.Equal(0, orchestrator.CallCount);
        var message = Assert.Single(logger.Messages);
        Assert.StartsWith("PipelineWorker disabled", message);
        Assert.Contains(expectedInLog, message);
    }

    private static ServiceProvider BuildProvider(IOrchestratorService orchestrator) =>
        new ServiceCollection()
            .AddScoped(_ => orchestrator)
            .BuildServiceProvider();

    private static PipelineWorker CreateWorker(
        IServiceProvider provider,
        Dictionary<string, string?> settings,
        ILogger<PipelineWorker> logger)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        return new PipelineWorker(
            provider, configuration, logger, new FixedTimeProvider(InsideWindow));
    }

    private sealed record PipelineCall(
        DateTime? Date, int MaxFixtures, int TopPicksPerFixture, int TopPicksOverall);

    private sealed class FakeOrchestratorService : IOrchestratorService
    {
        private readonly TaskCompletionSource<PipelineCall> _firstCall =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _callCount;

        public Task<PipelineCall> FirstCall => _firstCall.Task;
        public int CallCount => Volatile.Read(ref _callCount);

        public Task<PipelineResult> RunDailyPipelineAsync(
            DateTime? date = null,
            int maxFixtures = 50,
            int topPicksPerFixture = 10,
            int topPicksOverall = 30,
            CancellationToken ct = default)
        {
            Interlocked.Increment(ref _callCount);
            _firstCall.TrySetResult(
                new PipelineCall(date, maxFixtures, topPicksPerFixture, topPicksOverall));

            return Task.FromResult(new PipelineResult(
                InsideWindow.UtcDateTime, true, "fake", 0, 0, 0, 0, 0, 0, 0,
                new List<FixtureSummary>(), new List<StakeRecommendation>(), TimeSpan.Zero));
        }

        public Task<PipelineStatus> GetStatusAsync(CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task<List<FixtureSummary>> GetTodayFixturesAsync(CancellationToken ct = default) =>
            throw new NotSupportedException();
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class RecordingLogger : ILogger<PipelineWorker>
    {
        private readonly ConcurrentQueue<string> _messages = new();

        public IReadOnlyCollection<string> Messages => _messages;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            _messages.Enqueue(formatter(state, exception));
    }
}
