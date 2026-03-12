using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IReplayService
    {
        Task<List<ReplayData>> GetGames_Replay_Data(int player);
    }
}
