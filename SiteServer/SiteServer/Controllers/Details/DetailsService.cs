using SiteServer.DataBaseModel;
using SiteServer.Model;
using SiteServer.Repository.Add_To_DataBase;
using SiteServer.Repository.Get_List_Repository;
using SiteServer.Repository.Get_One_Repository;
using SiteServer.Repository.Update_Repository;

namespace SiteServer.Controllers.Details
{
    public class DetailsService : IDetailsService
    {
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IUpdate_Repository _update_Repository;

        public DetailsService(IAdd_To_DataBase add_To_DataBase, IGet_List_Repository get_List_Repository, IGet_One_Repository get_One_Repository, IUpdate_Repository update_Repository)
        {
            _add_To_DataBase = add_To_DataBase;
            _get_List_Repository = get_List_Repository;
            _get_One_Repository = get_One_Repository;
            _update_Repository = update_Repository;
        }

        public void AddDeveloperToGame(SubmitDeveloperDto data)
        {
            _add_To_DataBase.Add_To_developerandpublisher(data.GameId, 1, data.NewDeveloperId);
        }

        public void AddPublisherToGame(SubmitPublisherDto data)
        {
            _add_To_DataBase.Add_To_developerandpublisher(data.GameId, 2, data.NewPublisherId);
        }

        public async Task<GameDetailsDto?> GetGameDetailsAsync(int id)
        {
            var game = await _get_One_Repository.FindById_Game_listgame_Async(id);
            if (game == null) return null;

            var count = await _get_One_Repository.GetById_Game_countWalkthrough_Async(id);
            var gradeY = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 4);
            var gradeD = await _get_One_Repository.GetById_GameandPlayer_grade_Async(id, 3);

            return new GameDetailsDto
            {
                id = game.Id,
                name = game.Name,
                serie = game.Serie,
                year = game.Year,
                image = game.Id,
                count = count?.Value,
                gradeY = gradeY?.Grade_Value,
                gradeD = gradeD?.Grade_Value,
                developers = await _get_List_Repository.GetDevelopersById_Game_Async(id),
                publishers = await _get_List_Repository.GetPublishersById_Game_Async(id),
                gameLanguages = await _get_List_Repository.GetLanguagesById_Game_Async(id),
                dlcsY = await _get_List_Repository.GetDLCById_GameandPlayer_Async(id, 4),
                dlcsD = await _get_List_Repository.GetDLCById_GameandPlayer_Async(id, 3),
                achievementsY = await _get_List_Repository.GetAchievementsById_GameandPlayer_Async(id, 4),
                achievementsD = await _get_List_Repository.GetAchievementsById_GameandPlayer_Async(id, 3)
            };
        }

        public void SubmitNewLanguage(SubmitLanguageDto data)
        {
            _add_To_DataBase.Add_To_gamelanguage(Convert.ToInt32(data.GameId), Convert.ToInt32(data.NewLanguageId));
        }

        public List<CompanyDto> GetListOfCompanies()
        {
            return _get_List_Repository.GetListOfCompanies();
        }

        public void Add_To_wannaReplayGame(int id, int player)
        {
            _add_To_DataBase.Add_To_wannaReplayGame(id, player, "OPEN");
        }

        public void Add_To_wishList(int id, int player)
        {
            _add_To_DataBase.Add_To_wishList(id, player, "OPEN");
        }

        public WannaReplayGame GetOne_wannaReplayGame_ById_GameandPlayer(int id_game, int player)
        {
            return _get_One_Repository.Get_wannaReplayGame_ById_GameandPlayerandStatus(id_game, player, "OPEN");
        }

        public Grade GetOne_grade_ById_GameandPlayer(int id_game, int player)
        {
            return _get_One_Repository.Get_grade_ById_GameandPlayer(id_game, player);
        }

        public CountWalkthrough GetOne_countWalkthrough_ById_Game(int id_game)
        {
            return _get_One_Repository.Get_countWalkthrough_ById_Game(id_game);
        }

        public WishList GetOne_wishList_ById_GameandPlayer(int id_game, int player)
        {
            return _get_One_Repository.Get_wishList_ById_GameandPlayer(id_game, player, "OPEN");
        }

        public void Update_grade_Grade_Value(Grade grade, int newValue)
        {
            _update_Repository.Update_grade_ByGrade_Value(grade, newValue);
        }

        public void Update_countWalkthrough_Value(CountWalkthrough countWalkthrough, int newValue)
        {
            _update_Repository.Update_countwalkthrough_ByValue(countWalkthrough, newValue);
        }
    }
}
