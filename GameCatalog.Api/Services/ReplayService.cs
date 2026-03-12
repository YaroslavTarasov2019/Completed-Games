using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services
{
    public class ReplayService : IReplayService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IAdd_To_DataBase _add_To_DataBase;

        public ReplayService(IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository, IAdd_To_DataBase add_To_DataBase)
        {
            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
            _add_To_DataBase = add_To_DataBase;
        }

        public async Task<List<ReplayData>> GetGames_Replay_Data(int player)
        {
            List<CatalogModel> entities_all = await _get_List_Repository.GetReplayGames_Async(player);

            var entities = entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList();

            return entities.Select(game => new ReplayData
            {
                Id = game.Id,
                Name = game.Name,
                Serie = game.Serie,
                Year = game.Year,
                Image = game.Id,
                Count = game.Count
            }).ToList();
        }
    }
}
