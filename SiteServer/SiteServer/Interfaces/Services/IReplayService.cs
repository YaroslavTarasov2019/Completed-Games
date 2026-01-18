using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface IReplayService
    {
        Task<List<ReplayData>> GetGames_Replay_Data(int player);
    }
}
