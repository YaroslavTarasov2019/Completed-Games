using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Repository;

public class Delete_From_Repository(DBContext context) : IDelete_From_Repository
{
    public async Task DeleteFromAchievementInShop(int id)
    {
        var data = await context.AchievementPercentInShop.FindAsync(id);

        if (data != null)
        {
            context.AchievementPercentInShop.Remove(data);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteFromDeveloperAndPublisher(int id)
    {
        var data = await context.DeveloperAndPublisher.FindAsync(id);

        if (data != null)
        {
            context.DeveloperAndPublisher.Remove(data);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteFromLanguage(int id)
    {
        var data = await context.GameLanguage.FindAsync(id);

        if (data != null)
        {
            context.GameLanguage.Remove(data);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteFromPlatform(int id)
    {
        var data = await context.GamePlatform.FindAsync(id);

        if (data != null)
        {
            context.GamePlatform.Remove(data);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteFromAchievements(int id)
    {
        var data = await context.Achievement.FindAsync(id);

        if (data != null)
        {
            context.Achievement.Remove(data);
            await context.SaveChangesAsync();
        }
    }
    public async Task DeleteFromAchievementsInGame(int id)
    {
        var data = await context.AchievementPercentInGame.FindAsync(id);

        if (data != null)
        {
            context.AchievementPercentInGame.Remove(data);
            await context.SaveChangesAsync();
        }
    }
    public async Task DeleteFromAchievementsHighDifficulty(int id)
    {
        var data = await context.AchievementHighDifficulty.FindAsync(id);

        if (data != null)
        {
            context.AchievementHighDifficulty.Remove(data);
            await context.SaveChangesAsync();
        }
    }
    public async Task DeleteFromDLC(int id)
    {
        var data = await context.DLC.FindAsync(id);

        if (data != null)
        {
            context.DLC.Remove(data);
            await context.SaveChangesAsync();
        }
    }
}
