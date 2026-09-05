using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository
{
    public class Update_Repository: IUpdate_Repository
    {
        private readonly DBContext _context;

        public Update_Repository(DBContext context)
        {
            _context = context;
        }

        public void Update_achievement_ById_Game(Achievement achievement, int Id_Game)
        {
            achievement.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_achievement_ByPlayer(Achievement achievement, int Player)
        {
            achievement.Player = Player;
            _context.SaveChanges();
        }
        public void Update_achievement_ByText(Achievement achievement, string Text)
        {
            achievement.Text = Text;
            _context.SaveChanges();
        }

        public void Update_currency_ByRateToSEK(Currency currency, decimal rate_to_sek)
        {
            currency.Rate_to_sek = rate_to_sek;
            _context.SaveChanges();
        }

        public void Update_comment_ByText(Comment comment, string Text)
        {
            comment.Text = Text;
            _context.SaveChanges();
        }
        public void Update_comment_ByDate(Comment comment, string Date)
        {
            comment.Date = Date;
            _context.SaveChanges();
        }

        public void Update_company_ByName(Company company, string Name)
        {
            company.Name = Name;
            _context.SaveChanges();
        }
        public void Update_company_ByCountry(Company company, int Country)
        {
            company.Country = Country;
            _context.SaveChanges();
        }

        public void Update_country_ByName(Country country, string Name)
        {
            country.Name = Name;
            _context.SaveChanges();
        }

        public void Update_countwalkthrough_ById_Game(CountWalkthrough countWalkthrough, int Id_Game)
        {
            countWalkthrough.Id_Game = Id_Game;
            _context.SaveChanges();
        }

        public void Update_countwalkthrough_ByValue(CountWalkthrough countWalkthrough, int Value)
        {
            countWalkthrough.Value = Value;
            _context.SaveChanges();
        }

        public void Update_developerandpublisher_ById_Game(DeveloperAndPublisher developerAndPublisher, int Id_Game)
        {
            developerAndPublisher.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_developerandpublisher_ByType(DeveloperAndPublisher developerAndPublisher, int Type)
        {
            developerAndPublisher.Type = Type;
            _context.SaveChanges();
        }
        public void Update_developerandpublisher_ById_Company(DeveloperAndPublisher developerAndPublisher, int Id_Company)
        {
            developerAndPublisher.Id_Company = Id_Company;
            _context.SaveChanges();
        }

        public void Update_dlc_ById_Game(DLC dLC, int Id_Game)
        {
            dLC.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_dlc_ByPlayer(DLC dLC, int Player)
        {
            dLC.Player = Player;
            _context.SaveChanges();
        }
        public void Update_dlc_ByName(DLC dLC, string Name)
        {
            dLC.Name = Name;
            _context.SaveChanges();
        }
        public void Update_dlc_ByCount(DLC dLC, int Count)
        {
            dLC.Count = Count;
            _context.SaveChanges();
        }

        public void Update_gamelanguage_ByGame_ID(GameLanguage gameLanguage, int Game_ID)
        {
            gameLanguage.Game_ID = Game_ID;
            _context.SaveChanges();
        }
        public void Update_gamelanguage_ByLanguage_Id(GameLanguage gameLanguage, int Language_Id)
        {
            gameLanguage.Language_Id = Language_Id;
            _context.SaveChanges();
        }

        public void Update_gameOfTheYear_ById_Game(GameOfTheYear gameOfTheYear, int Id_Game)
        {
            gameOfTheYear.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_gameOfTheYear_ByPlayer(GameOfTheYear gameOfTheYear, int Player)
        {
            gameOfTheYear.Player = Player;
            _context.SaveChanges();
        }
        public void Update_gameOfTheYear_ByStatus(GameOfTheYear gameOfTheYear, int Status)
        {
            gameOfTheYear.Status = Status;
            _context.SaveChanges();
        }

        public void Update_gameplatform_ById_Game(GamePlatform gamePlatform, int Id_Game)
        {
            gamePlatform.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_gameplatform_ByPlatform(GamePlatform gamePlatform, int Platform)
        {
            gamePlatform.Platform = Platform;
            _context.SaveChanges();
        }

        public void Update_grade_ById_Game(Grade grade, int Id_Game)
        {
            grade.Id_Game = Id_Game;
            _context.SaveChanges();
        }
        public void Update_grade_ByPlayer(Grade grade, int Player)
        {
            grade.Player = Player;
            _context.SaveChanges();
        }

        public void Update_grade_ByGrade_Value(Grade grade, int Grade_Value)
        {
            grade.Grade_Value = Grade_Value;
            _context.SaveChanges();
        }

        public async Task Update_grade_ByGrade_Value_Async(Grade grade, int Grade_Value)
        {
            grade.Grade_Value = Grade_Value;
            await _context.SaveChangesAsync();
        }

        public void Update_importantword_ByWord(ImportantWord importantWord, string Word)
        {
            importantWord.Word = Word;
            _context.SaveChanges();
        }

        public void Update_language_ByName(Language language, string Name)
        {
            language.Name = Name;
            _context.SaveChanges();
        }

        public void Update_game_ByName(Game game, string Name)
        {
            game.Name = Name;
            _context.SaveChanges();
        }
        public void Update_game_BySerie(Game game, int Serie)
        {
            game.Serie = Serie;
            _context.SaveChanges();
        }
        public void Update_game_ByYear(Game game, int Year)
        {
            game.Year = Year;
            _context.SaveChanges();
        }

        public void Update_own_ByGame(Own own, string Game)
        {
            throw new NotImplementedException();
        }
        public void Update_own_ByShop(Own own, int Shop)
        {
            throw new NotImplementedException();
        }
        public void Update_own_ByPrice(Own own, int Price)
        {
            throw new NotImplementedException();
        }
        public void Update_own_ByDate(Own own, string Date)
        {
            throw new NotImplementedException();
        }

        public void Update_ownlistgame_ById_Game(OwnListGame ownListGame, int Id_Game)
        {
            throw new NotImplementedException();
        }
        public void Update_ownlistgame_ByType(OwnListGame ownListGame, string Type)
        {
            throw new NotImplementedException();
        }
        public void Update_ownlistgame_ByID_Own(OwnListGame ownListGame, int ID_Own)
        {
            throw new NotImplementedException();
        }

        public void Update_platform_ByName(Platform platform, string Name)
        {
            throw new NotImplementedException();
        }
        public void Update_platform_ByEmulator(Platform platform, string Emulator)
        {
            throw new NotImplementedException();
        }
        public void Update_platform_ByVersion(Platform platform, string Version)
        {
            throw new NotImplementedException();
        }

        public void Update_serie_ByValue(Serie serie, string Value)
        {
            throw new NotImplementedException();
        }

        public void Update_setting_ByProperty(Setting setting, string Property)
        {
            throw new NotImplementedException();
        }
        public void Update_setting_ByValue(Setting setting, string Value)
        {
            throw new NotImplementedException();
        }

        public void Update_wannareplaygame_ById_Game(WannaReplayGame wannaReplayGame, int Id_Game)
        {
            throw new NotImplementedException();
        }
        public void Update_wannareplaygame_ByPlayer(WannaReplayGame wannaReplayGame, int Player)
        {
            throw new NotImplementedException();
        }
        public void Update_wannareplaygame_ByStatus(WannaReplayGame wannaReplayGame, string Status)
        {
            wannaReplayGame.Status = Status;
            _context.SaveChanges();
        }

        public void Update_wishlist_ById_Game(WishList wishList, int Id_Game)
        {
            throw new NotImplementedException();
        }
        public void Update_wishlist_ByPlayer(WishList wishList, int Player)
        {
            throw new NotImplementedException();
        }
        public void Update_wishlist_ByStatus(WishList wishList, string Status)
        {
            wishList.Status = Status;
            _context.SaveChanges();
        }
    }
}
