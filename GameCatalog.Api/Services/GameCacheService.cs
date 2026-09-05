using Microsoft.AspNetCore.OutputCaching;

public class GameCacheService : IGameCacheService
{
    private readonly IOutputCacheStore _cacheStore;

    public GameCacheService(IOutputCacheStore cacheStore)
    {
        _cacheStore = cacheStore;
    }

    public async Task InvalidateAsync()
    {
        await _cacheStore.EvictByTagAsync("games", default);
    }
}