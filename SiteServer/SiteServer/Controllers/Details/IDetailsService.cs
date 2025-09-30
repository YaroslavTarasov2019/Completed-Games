using SiteServer.Model.Authentication;
using SiteServer.Model;
using SiteServer.DataBaseModel;

namespace SiteServer.Controllers.Details
{
    public interface IDetailsService
    {
        void AddDeveloperToGame(SubmitDeveloperDto data);
        void AddPublisherToGame(SubmitPublisherDto data);
        Task<GameDetailsDto?> GetGameDetailsAsync(int id);
        void SubmitNewLanguage(SubmitLanguageDto data);
        List<CompanyDto> GetListOfCompanies();
        void Add_To_wannaReplayGame(int id, int player);
        void Add_To_wishList(int id, int player);
        WannaReplayGame GetOne_wannaReplayGame_ById_GameandPlayer(int id_game, int player);
        Grade GetOne_grade_ById_GameandPlayer(int id_game, int player);
        CountWalkthrough GetOne_countWalkthrough_ById_Game(int id_game);
        WishList GetOne_wishList_ById_GameandPlayer(int id_game, int player);
        void Update_grade_Grade_Value(Grade grade, int grade_value);
        void Update_countWalkthrough_Value(CountWalkthrough countWalkthrough, int newValue);
    }
}
