using Microsoft.EntityFrameworkCore;
using SiteServer.DataBaseModel;

namespace SiteServer.Interfaces.Repository
{
    public interface IAdd_To_DataBase
    {
        void Add_To_listgame(string name, int serie, int year);
        void Add_To_grade(int id_game, int player, int grade_value);
        void Add_To_countWalkthrough(int id_game, int value);
        void Add_To_country(string name);
        void Add_To_achievement(int id_game, int player, string text);
        void Add_To_commentforgame(int id_game, int player, string text, DateTime created_at, DateTime updated_at);
        void Add_To_language(string name);
        void Add_To_serie(string value);
        void Add_To_importantWord(string word);
        void Add_To_developerandpublisher(int id_game, int type, int id_company);
        void Add_To_dlc(int id_game, int player, string name, int count);
        void Add_To_gameplatform(int id_game, int platform);
        void Add_To_own(string game, int shop, double price, string date, int player, string currency);
        void Add_To_ownListGame(int id_game, string type, int id_own);
        void Add_To_comment(string text, string date);
        void Add_To_platform(string name, string emulator, string version);
        void Add_To_setting(string property, string value);
        void Add_To_company(string name, int country);
        void Add_To_gamelanguage(int game_id, int language_id);
        void Add_To_gameOfTheYear(int id_game, int player, int status);
        void Add_To_wannaReplayGame(int id_game, int player, string status);
        void Add_To_wishList(int id_game, int player, string status);
        void Add_To_customRatingGroup(string name, int player, int gradeOfGroup);
        int Add_To_customRatingGroup_withReturnId(string name, int player, int gradeOfGroup);
        void Add_To_customRatingGroupListGame(int gameId, int customRatingGroupId);

        int Add_To_own_With_return(string game, int shop, double price, string date, int player, string currency);
    }
}
