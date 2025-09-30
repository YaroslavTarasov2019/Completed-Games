using SiteServer.Server.Model;
using SiteServer.Repository.Get_One_Repository;
using SiteServer.Repository.Add_To_DataBase;

namespace SiteServer.Controllers.Table
{
    public class TableService : ITableService
    {
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_One_Repository _get_One_Repository;

        public TableService(IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository)
        {
            _add_To_DataBase = add_To_DataBase;
            _get_One_Repository = get_One_Repository;
        }
        
        public void AddRowDB(MyModel model)
        {
            switch (model.Table.ToString())
            {
                case "listgame":
                    {
                        _add_To_DataBase.Add_To_listgame(model.Value1, Convert.ToInt32(model.Value2), Convert.ToInt32(model.Value3));

                        int gameData = _get_One_Repository.GetIdOfGameByName(model.Value1);

                        _add_To_DataBase.Add_To_grade(gameData, 3, 0);
                        _add_To_DataBase.Add_To_grade(gameData, 4, 0);

                        _add_To_DataBase.Add_To_countWalkthrough(gameData, 0);
                        break;
                    }
                case "country":
                    {                            
                        _add_To_DataBase.Add_To_country(model.Value1);
                        break;
                    }
                case "developerandpublisher":
                    {
                        _add_To_DataBase.Add_To_developerandpublisher(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2), Convert.ToInt32(model.Value3));
                        break;
                    }
                case "dlc":
                    {
                        _add_To_DataBase.Add_To_dlc(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2), model.Value3, Convert.ToInt32(model.Value4));
                        break;
                    }
                case "gameplatform":
                    {
                        _add_To_DataBase.Add_To_gameplatform(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2));
                        break;
                    }
                case "own":
                    {
                        _add_To_DataBase.Add_To_own(model.Value1, Convert.ToInt32(model.Value2), Convert.ToInt32(model.Value3), model.Value4);
                        break;
                    }
                case "ownListGame":
                    {
                        _add_To_DataBase.Add_To_ownListGame(Convert.ToInt32(model.Value1), model.Value2, Convert.ToInt32(model.Value3));
                        break;
                    }
                case "platform":
                    {
                        _add_To_DataBase.Add_To_platform(model.Value1, model.Value2, model.Value3);
                        break;
                    }
                case "setting":
                    {
                        _add_To_DataBase.Add_To_setting(model.Value1, model.Value2);
                        break;
                    }
                case "comment":
                    {
                        _add_To_DataBase.Add_To_comment(model.Value1, model.Value2);
                        break;
                    }
                case "language":
                    {
                        _add_To_DataBase.Add_To_language(model.Value1);
                        break;
                    }
                case "company":
                    {
                        _add_To_DataBase.Add_To_company(model.Value1, Convert.ToInt32(model.Value2));
                        break;
                    }
                case "gamelanguage":
                    {
                        _add_To_DataBase.Add_To_gamelanguage(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2));
                        break;
                    }
                case "grade":
                    {
                        _add_To_DataBase.Add_To_grade(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2), Convert.ToInt32(model.Value3));
                        break;
                    }
                case "countWalktrough":
                    {
                        _add_To_DataBase.Add_To_countWalkthrough(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2));
                        break;
                    }
                case "serie":
                    {
                        _add_To_DataBase.Add_To_serie(model.Value1);
                        break;
                    }
                case "importantWord":
                    {
                        _add_To_DataBase.Add_To_importantWord(model.Value1);
                        break;
                    }
                case "achievement":
                    {
                        _add_To_DataBase.Add_To_achievement(Convert.ToInt32(model.Value1), Convert.ToInt32(model.Value2), model.Value3);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }
    }
}
