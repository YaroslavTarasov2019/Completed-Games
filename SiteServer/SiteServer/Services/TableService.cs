using SiteServer.Interfaces.Repository;
using SiteServer.Interfaces.Services;
using SiteServer.Server.Model;

namespace SiteServer.Services
{
    public class TableService : ITableService
    {
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IGet_List_Repository _get_List_Repository;

        public TableService(IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository, IGet_List_Repository get_List_Repository)
        {
            _add_To_DataBase = add_To_DataBase;
            _get_One_Repository = get_One_Repository;
            _get_List_Repository = get_List_Repository;
        }

        private void AddListGame(MyModel m)
        {
            _add_To_DataBase.Add_To_listgame(m.Value1, ToInt(m.Value2), ToInt(m.Value3));
            int gameId = _get_One_Repository.GetIdOfGameByName(m.Value1);
            _add_To_DataBase.Add_To_grade(gameId, 3, 0);
            _add_To_DataBase.Add_To_grade(gameId, 4, 0);
            _add_To_DataBase.Add_To_countWalkthrough(gameId, 0);
        }

        private static int ToInt(string s) => int.TryParse(s, out var i) ? i : 0;

        public void AddRowDB(MyModel model)
        {
            Dictionary<string, Action<MyModel>> _addActions = new Dictionary<string, Action<MyModel>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = AddListGame,
                ["country"] = m => _add_To_DataBase.Add_To_country(m.Value1),
                ["developerandpublisher"] = m => _add_To_DataBase.Add_To_developerandpublisher(ToInt(m.Value1), ToInt(m.Value2), ToInt(m.Value3)),
                ["dlc"] = m => _add_To_DataBase.Add_To_dlc(ToInt(m.Value1), ToInt(m.Value2), m.Value3, ToInt(m.Value4)),
                ["gameplatform"] = m => _add_To_DataBase.Add_To_gameplatform(ToInt(m.Value1), ToInt(m.Value2)),
                ["own"] = m => _add_To_DataBase.Add_To_own(m.Value1, ToInt(m.Value2), ToInt(m.Value3), m.Value4, 0, ""),
                ["ownListGame"] = m => _add_To_DataBase.Add_To_ownListGame(ToInt(m.Value1), ToInt(m.Value2), ToInt(m.Value3)),
                ["platform"] = m => _add_To_DataBase.Add_To_platform(m.Value1, m.Value2, m.Value3),
                ["setting"] = m => _add_To_DataBase.Add_To_setting(m.Value1, m.Value2),
                ["comment"] = m => _add_To_DataBase.Add_To_comment(m.Value1, m.Value2),
                ["language"] = m => _add_To_DataBase.Add_To_language(m.Value1),
                ["company"] = m => _add_To_DataBase.Add_To_company(m.Value1, ToInt(m.Value2)),
                ["gamelanguage"] = m => _add_To_DataBase.Add_To_gamelanguage(ToInt(m.Value1), ToInt(m.Value2)),
                ["grade"] = m => _add_To_DataBase.Add_To_grade(ToInt(m.Value1), ToInt(m.Value2), ToInt(m.Value3)),
                ["countWalktrough"] = m => _add_To_DataBase.Add_To_countWalkthrough(ToInt(m.Value1), ToInt(m.Value2)),
                ["serie"] = m => _add_To_DataBase.Add_To_serie(m.Value1),
                ["importantWord"] = m => _add_To_DataBase.Add_To_importantWord(m.Value1),
                ["achievement"] = m => _add_To_DataBase.Add_To_achievement(ToInt(m.Value1), ToInt(m.Value2), m.Value3),
            };

            if (_addActions.TryGetValue(model.Table.ToString(), out var action))
                action(model);    
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton)
        {
            var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = _get_List_Repository.ListGame_ModelRet,
                ["country"] = _get_List_Repository.Country_ModelRet,
                ["developerandpublisher"] = _get_List_Repository.DeveloperAndPublisher_ModelRet,
                ["dlc"] = _get_List_Repository.DLC_ModelRet,
                ["gameplatform"] = _get_List_Repository.GamePlatform_ModelRet,
                ["own"] = _get_List_Repository.Own_ModelRet,
                ["ownListGame"] = _get_List_Repository.OwnListGame_ModelRet,
                ["platform"] = _get_List_Repository.Platform_ModelRet,
                ["setting"] = _get_List_Repository.Setting_ModelRet,
                ["comment"] = _get_List_Repository.Comment_ModelRet,
                ["company"] = _get_List_Repository.Company_ModelRet,
                ["language"] = _get_List_Repository.Language_ModelRet,
                ["imagefile"] = _get_List_Repository.Company_ModelRet, // ошибка
                ["gamelanguage"] = _get_List_Repository.GameLanguage_ModelRet,
                ["grade"] = _get_List_Repository.Grade_ModelRet,
                ["countWalktrough"] = _get_List_Repository.CountWalktrough_ModelRet,
                ["serie"] = _get_List_Repository.Serie_ModelRet,
                ["importantWord"] = _get_List_Repository.ImportantWord_ModelRet,
                ["achievement"] = _get_List_Repository.Achievement_ModelRet,
                ["wishlist"] = _get_List_Repository.Wishlist_ModelRet
            };

            return actions.TryGetValue(submitButton, out var func)
                ? func()
                : Enumerable.Empty<IDictionary<string, object>>();
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByNameCropped(string submitButton)
        {
            var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = _get_List_Repository.ListGame_ModelRetCropped,
                ["country"] = _get_List_Repository.Country_ModelRet,
                ["developerandpublisher"] = _get_List_Repository.DeveloperAndPublisher_ModelRet,
                ["dlc"] = _get_List_Repository.DLC_ModelRet,
                ["gameplatform"] = _get_List_Repository.GamePlatform_ModelRet,
                ["own"] = _get_List_Repository.Own_ModelRetCropped,
                ["ownListGame"] = _get_List_Repository.OwnListGame_ModelRet,
                ["platform"] = _get_List_Repository.Platform_ModelRet,
                ["setting"] = _get_List_Repository.Setting_ModelRet,
                ["comment"] = _get_List_Repository.Comment_ModelRet,
                ["company"] = _get_List_Repository.Company_ModelRet,
                ["language"] = _get_List_Repository.Language_ModelRet,
                ["imagefile"] = _get_List_Repository.Company_ModelRet, // ошибка
                ["gamelanguage"] = _get_List_Repository.GameLanguage_ModelRet,
                ["grade"] = _get_List_Repository.Grade_ModelRet,
                ["countWalktrough"] = _get_List_Repository.CountWalktrough_ModelRet,
                ["serie"] = _get_List_Repository.Serie_ModelRet,
                ["importantWord"] = _get_List_Repository.ImportantWord_ModelRet,
                ["achievement"] = _get_List_Repository.Achievement_ModelRet,
                ["wishlist"] = _get_List_Repository.Wishlist_ModelRet
            };

            return actions.TryGetValue(submitButton, out var func)
                ? func()
                : Enumerable.Empty<IDictionary<string, object>>();
        }
    }
}
