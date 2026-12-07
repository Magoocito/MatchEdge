using Microsoft.Extensions.DependencyInjection;

namespace MatchEdge.Infrastructure.Services;

public static class FmStoreServiceCollectionExtensions
{
    public static IServiceCollection AddFmStores(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(_ => new FmSnapshotStore(connectionString));
        services.AddSingleton(_ => new FmOutcomeStore(connectionString));
        return services;
    }
}
