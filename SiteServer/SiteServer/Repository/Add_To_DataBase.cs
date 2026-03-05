using SiteServer.Contexts;
using SiteServer.DataBaseModel;
using SiteServer.Interfaces.Repository;
using System.Numerics;

namespace SiteServer.Repository
{
    public class Add_To_DataBase: IAdd_To_DataBase
    {
        private readonly DBContext _context;

        public Add_To_DataBase(DBContext context)
        {
            _context = context;
        }

        public void Add_To_listgame(string name, int serie, int year)
        {
            _context.listgame.Add(new ListGame
            {
                Name = name,
                Serie = serie,
                Year = year
            });
            _context.SaveChanges();
        }

        public void Add_To_grade(int id_game, int player, int grade_value)
        {
            _context.grade.Add(new Grade
            {
                Id_Game = id_game,
                Player = player,
                Grade_Value = grade_value
            });
            _context.SaveChanges();
        }

        public void Add_To_countWalkthrough(int id_game, int value)
        {
            _context.countWalkthrough.Add(new CountWalkthrough
            {
                Id_Game = id_game,
                Value = value
            });
            _context.SaveChanges();
        }

        public void Add_To_country(string name)
        {
            _context.country.Add(new Country
            {
                Name = name
            });
            _context.SaveChanges();
        }

        public void Add_To_achievement(int id_game, int player, string text)
        {
            _context.achievement.Add(new Achievement
            {
                Id_Game = id_game,
                Player = player,
                Text = text
            });
            _context.SaveChanges();
        }

        public void Add_To_commentforgame(int id_game, int player, string text, DateTime created_at, DateTime updated_at)
        {
            _context.commentForGame.Add(new CommentForGame
            {
                GameId = id_game,
                Player = player,
                Text = text,
                Created_At = created_at,
                Updated_At = updated_at
            });
            _context.SaveChanges();
        }

        public void Add_To_language(string name)
        {
            _context.language.Add(new Language
            {
                Name = name
            });
            _context.SaveChanges();
        }

        public void Add_To_serie(string value)
        {
            _context.serie.Add(new Serie
            {
                Value = value
            });
            _context.SaveChanges();
        }

        public void Add_To_importantWord(string word)
        {
            _context.importantWord.Add(new ImportantWord
            {
                Word = word
            });
            _context.SaveChanges();
        }

        public void Add_To_developerandpublisher(int id_game, int type, int id_company)
        {
            _context.developerandpublisher.Add(new DeveloperAndPublisher
            {
                Id_Game = id_game,
                Type = type,
                Id_Company = id_company
            });
            _context.SaveChanges();
        }

        public void Add_To_dlc(int id_game, int player, string name, int count)
        {
            _context.dlc.Add(new DLC
            {
                Id_Game = id_game,
                Player = player,
                Name = name,
                Count = count
            });
            _context.SaveChanges();

        }

        public void Add_To_gameplatform(int id_game, int platform)
        {
            _context.gameplatform.Add(new GamePlatform
            {
                Id_Game = id_game,
                Platform = platform
            });
            _context.SaveChanges();
        }

        public void Add_To_own(string game, int shop, double price, string date, int player, string currency)
        {
            _context.own.Add(new Own
            {
                Game = game,
                Shop = shop,
                Price = price,
                Date = date
            });
            _context.SaveChanges();
        }

        public int Add_To_own_With_return(string game, int shop, double price, string date, int player, string currency)
        {
            var operation = new Own
            {
                Game = game,
                Shop = shop,
                Price = price,
                Date = date,
                Player = player,
                Currency = currency
            };
            _context.own.Add(operation);
            _context.SaveChanges();

            return operation.Id;
        }

        public void Add_To_ownListGame(int id_game, string type, int id_own)
        {
            _context.ownListGame.Add(new OwnListGame
            {
                Id_Game = id_game,
                Type = type,
                ID_Own = id_own
            });
            _context.SaveChanges();
        }

        public void Add_To_comment(string text, string date)
        {
            _context.comment.Add(new Comment
            {
                Text = text,
                Date = date
            });
            _context.SaveChanges();
        }

        public void Add_To_platform(string device, string emulator, string version)
        {
            _context.platform.Add(new Platform
            {
                Device = device,
                Emulator = emulator,
                Version = version
            });
            _context.SaveChanges();
        }

        public void Add_To_setting(string property, string value)
        {
            _context.setting.Add(new Setting
            {
                Property = property,
                Value = value
            });
            _context.SaveChanges();
        }

        public void Add_To_company(string name, int country)
        {
            _context.company.Add(new Company
            {
                Name = name,
                Country = country
            });
            _context.SaveChanges();
        }

        public void Add_To_gamelanguage(int game_id, int language_id)
        {
            _context.gamelanguage.Add(new GameLanguage
            {
                Game_ID = game_id,
                Language_Id = language_id
            });
            _context.SaveChanges();
        }

        public void Add_To_gameOfTheYear(int id_game, int player, int status)
        {
            _context.gameOfTheYear.Add(new GameOfTheYear
            {
                Id_Game = id_game,
                Player = player,
                Status = status
            });
            _context.SaveChanges();
        }

        public void Add_To_wannaReplayGame(int id_game, int player, string status)
        {
            _context.wannaReplayGame.Add(new WannaReplayGame
            {
                Id_Game = id_game,
                Player = player,
                Status = status
            });
            _context.SaveChanges();
        }

        public void Add_To_wishList(int id_game, int player, string status)
        {
            _context.wishList.Add(new WishList
            {
                Id_Game = id_game,
                Player = player,
                Status = status
            });
            _context.SaveChanges();
        }

        public void Add_To_customRatingGroup(string name, int player, int gradeOfGroup)
        {
            _context.customRatingGroup.Add(new CustomRatingGroup
            {
                Name = name,
                Player = player,
                GradeOfGroup = gradeOfGroup
            });
            _context.SaveChanges();
        }

        public int Add_To_customRatingGroup_withReturnId(string name, int player, int gradeOfGroup)
        {
            var entity = new CustomRatingGroup
            {
                Name = name,
                Player = player,
                GradeOfGroup = gradeOfGroup
            };

            _context.customRatingGroup.Add(entity);
            _context.SaveChanges();

            return entity.ID;
        }

        public void Add_To_customRatingGroupListGame(int gameId, int customRatingGroupId)
        {
            _context.customRatingGroupListGame.Add(new CustomRatingGroupListGame
            {
                GameId = gameId,
                CustomRatingGroupId = customRatingGroupId
            });
            _context.SaveChanges();
        }
    }
}
