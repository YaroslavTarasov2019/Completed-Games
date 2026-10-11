using Microsoft.AspNetCore.OutputCaching;

namespace GameCatalog.Api.Services;

public class GameCacheService(IOutputCacheStore cacheStore) : IGameCacheService
{
    public async Task InvalidateAsync()
    {
        await cacheStore.EvictByTagAsync("games", default);
    }
}