using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IDelete_From_Repository
    {
        Task DeleteFromAchievementInShop(int id);
        Task DeleteFromDeveloperAndPublisher(int id);
        Task DeleteFromLanguage(int id);
        Task DeleteFromPlatform(int id);
        Task DeleteFromAchievements(int id);
        Task DeleteFromAchievementsInGame(int id);
        Task DeleteFromAchievementsHighDifficulty(int id);
        Task DeleteFromDLC(int id);
    }
}
