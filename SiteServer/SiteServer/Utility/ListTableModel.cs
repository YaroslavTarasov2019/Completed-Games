using SiteServer.DataBaseModel;
using System.Collections.Generic;
using System.Linq;
using SiteServer.Contexts;
using System;
using SiteServer.Model;

namespace SiteServer.Utility
{
    public class ListTableModel
    {
        private readonly DBContext _DBContext = new DBContext();


        public IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton)
        {
            string titleText = string.Empty;
            switch (submitButton)
            {
                case "listgame":
                    {
                        titleText = "listgame";
                        return ListGame_ModelRet();
                    }
                case "country":
                    {
                        titleText = "country";
                        return Country_ModelRet();
                    }
                case "developerandpublisher":
                    {
                        titleText = "developerandpublisher";
                        return DeveloperAndPublisher_ModelRet();
                    }
                case "dlc":
                    {
                        titleText = "dlc";
                        return DLC_ModelRet();
                    }
                case "gameplatform":
                    {
                        titleText = "gameplatform";
                        return GamePlatform_ModelRet();
                    }
                case "own":
                    {
                        titleText = "own";
                        return Own_ModelRet();
                    }
                case "ownListGame":
                    {
                        titleText = "ownListGame";
                        return OwnListGame_ModelRet();
                    }
                case "platform":
                    {
                        titleText = "platform";
                        return Platform_ModelRet();
                    }
                case "setting":
                    {
                        titleText = "setting";
                        return Setting_ModelRet();
                    }
                case "comment":
                    {
                        titleText = "comment";
                        return Comment_ModelRet();
                    }
                case "company":
                    {
                        titleText = "company";
                        return Company_ModelRet();
                    }
                case "language":
                    {
                        titleText = "language";
                        return Language_ModelRet();
                    }
                case "imagefile":
                    {
                        titleText = "imagefile";
                        return Company_ModelRet();
                    }
                case "gamelanguage":
                    {
                        titleText = "gamelanguage";
                        return GameLanguage_ModelRet();
                    }
                case "grade":
                    {
                        titleText = "grade";
                        return Grade_ModelRet();
                    }
                case "countWalktrough":
                    {
                        titleText = "countWalktrough";
                        return CountWalktrough_ModelRet();
                    }
                case "serie":
                    {
                        titleText = "serie";
                        return Serie_ModelRet();
                    }
                case "importantWord":
                    {
                        titleText = "importantWord";
                        return ImportantWord_ModelRet();
                    }
                case "achievement":
                    {
                        titleText = "achievement";
                        return Achievement_ModelRet();
                    }
                default:
                    {
                        return new List<IDictionary<string, object>>();
                    }
            }
        }



        public List<IDictionary<string, object>> ListGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.listgame.Select((ListGame e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Name", e.Name },
                { "Serie", e.Serie },
                { "Year", e.Year }
            }).ToList());
        }

        public List<IDictionary<string, object>> Country_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.country.Select((Country e) => new Dictionary<string, object>
            {
                { "Id", e.ID },
                { "Name", e.Name }
            }).ToList());
        }

        public List<IDictionary<string, object>> DeveloperAndPublisher_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.developerandpublisher.Select((DeveloperAndPublisher e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Id_Game },
                { "Type", e.Type },
                { "Id_Company", e.Id_Company }
            }).ToList());
        }

        public List<IDictionary<string, object>> DLC_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.dlc.Select((DLC e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Id_Game },
                { "Player", e.Player },
                { "Name", e.Name },
                { "Count", e.Count }
            }).ToList());
        }

        public List<IDictionary<string, object>> GamePlatform_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.gameplatform.Select((GamePlatform e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Id_Game },
                { "Platform", e.Platform }
            }).ToList());
        }

        public List<IDictionary<string, object>> Own_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.own.Select((Own e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Game },
                { "Shop", e.Shop },
                { "Price", e.Price },
                { "Date", e.Date }
            }).ToList());
        }

        public List<IDictionary<string, object>> OwnListGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.ownListGame.Select((OwnListGame e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Id_Game", e.Id_Game },
                { "Type", e.Type },
                { "ID_Own", e.ID_Own }
            }).ToList());
        }

        public List<IDictionary<string, object>> Platform_ModelRet()
        {
            return new List<IDictionary< string, object>> (_DBContext.platform.Select((Platform e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Name },
                { "Emulator", e.Emulator },
                { "Version", e.Version }
            }).ToList());

        }

        public List<IDictionary<string, object>> Setting_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.setting.Select((Setting e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Property", e.Property },
                { "Value", e.Value }
            }).ToList());

        }

        public List<IDictionary<string, object>> Comment_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.comment.Select((Comment e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Text", e.Text },
                { "Date", e.Date }
            }).ToList());

        }

        public List<IDictionary<string, object>> Language_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.language.Select((Language e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Name }
            }).ToList());

        }


        public List<IDictionary<string, object>> Company_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.company.Select((Company e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Name },
                { "Country", e.Country }
            }).ToList());

        }

        public List<IDictionary<string, object>> GameLanguage_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.gamelanguage.Select((GameLanguage e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Game_ID", e.Game_ID },
                { "Language_Id", e.Language_Id }
            }).ToList());

        }

        public List<IDictionary<string, object>> Grade_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.grade.Select((Grade e) => new Dictionary<string, object>
                        {
                            { "ID", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Grade_Value", e.Grade_Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CountWalktrough_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.countWalkthrough.Select((CountWalkthrough e) => new Dictionary<string, object>
                        {
                            { "ID", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Serie_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.serie.Select((Serie e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> ImportantWord_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.importantWord.Select((ImportantWord e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Word", e.Word }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Achievement_ModelRet()
        {
            return new List<IDictionary<string, object>>(_DBContext.achievement.Select((Achievement e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Text", e.Text }
                        }).ToList());

        }







    }
}
