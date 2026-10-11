using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository;

public class Update_Repository(DBContext context) : IUpdate_Repository
{
    public void Update_achievement_ById_Game(Achievement achievement, int Id_Game)
    {
        achievement.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_achievement_ByPlayer(Achievement achievement, int Player)
    {
        achievement.Player = Player;
        context.SaveChanges();
    }
    public void Update_achievement_ByText(Achievement achievement, string Text)
    {
        achievement.Text = Text;
        context.SaveChanges();
    }

    public void Update_currency_ByRateToSEK(Currency currency, decimal rate_to_sek)
    {
        currency.Rate_to_sek = rate_to_sek;
        context.SaveChanges();
    }

    public void Update_comment_ByText(Comment comment, string Text)
    {
        comment.Text = Text;
        context.SaveChanges();
    }
    public void Update_comment_ByDate(Comment comment, string Date)
    {
        comment.Date = Date;
        context.SaveChanges();
    }

    public void Update_company_ByName(Company company, string Name)
    {
        company.Name = Name;
        context.SaveChanges();
    }
    public void Update_company_ByCountry(Company company, int Country)
    {
        company.Country = Country;
        context.SaveChanges();
    }

    public void Update_country_ByName(Country country, string Name)
    {
        country.Name = Name;
        context.SaveChanges();
    }

    public void Update_countwalkthrough_ById_Game(CountWalkthrough countWalkthrough, int Id_Game)
    {
        countWalkthrough.Id_Game = Id_Game;
        context.SaveChanges();
    }

    public void Update_countwalkthrough_ByValue(CountWalkthrough countWalkthrough, int Value)
    {
        countWalkthrough.Value = Value;
        context.SaveChanges();
    }

    public void Update_developerandpublisher_ById_Game(DeveloperAndPublisher developerAndPublisher, int Id_Game)
    {
        developerAndPublisher.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_developerandpublisher_ByType(DeveloperAndPublisher developerAndPublisher, int Type)
    {
        developerAndPublisher.Type = Type;
        context.SaveChanges();
    }
    public void Update_developerandpublisher_ById_Company(DeveloperAndPublisher developerAndPublisher, int Id_Company)
    {
        developerAndPublisher.Id_Company = Id_Company;
        context.SaveChanges();
    }

    public void Update_dlc_ById_Game(DLC dLC, int Id_Game)
    {
        dLC.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_dlc_ByPlayer(DLC dLC, int Player)
    {
        dLC.Player = Player;
        context.SaveChanges();
    }
    public void Update_dlc_ByName(DLC dLC, string Name)
    {
        dLC.Name = Name;
        context.SaveChanges();
    }
    public void Update_dlc_ByCount(DLC dLC, int Count)
    {
        dLC.Count = Count;
        context.SaveChanges();
    }

    public void Update_gamelanguage_ByGame_ID(GameLanguage gameLanguage, int Game_ID)
    {
        gameLanguage.Game_ID = Game_ID;
        context.SaveChanges();
    }
    public void Update_gamelanguage_ByLanguage_Id(GameLanguage gameLanguage, int Language_Id)
    {
        gameLanguage.Language_Id = Language_Id;
        context.SaveChanges();
    }

    public void Update_gameOfTheYear_ById_Game(GameOfTheYear gameOfTheYear, int Id_Game)
    {
        gameOfTheYear.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_gameOfTheYear_ByPlayer(GameOfTheYear gameOfTheYear, int Player)
    {
        gameOfTheYear.Player = Player;
        context.SaveChanges();
    }
    public void Update_gameOfTheYear_ByStatus(GameOfTheYear gameOfTheYear, int Status)
    {
        gameOfTheYear.Status = Status;
        context.SaveChanges();
    }

    public void Update_gameplatform_ById_Game(GamePlatform gamePlatform, int Id_Game)
    {
        gamePlatform.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_gameplatform_ByPlatform(GamePlatform gamePlatform, int Platform)
    {
        gamePlatform.Platform = Platform;
        context.SaveChanges();
    }

    public void Update_grade_ById_Game(Grade grade, int Id_Game)
    {
        grade.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_grade_ByPlayer(Grade grade, int Player)
    {
        grade.Player = Player;
        context.SaveChanges();
    }

    public void Update_grade_ByGrade_Value(Grade grade, int Grade_Value)
    {
        grade.Grade_Value = Grade_Value;
        context.SaveChanges();
    }

    public async Task Update_grade_ByGrade_Value_Async(Grade grade, int Grade_Value)
    {
        grade.Grade_Value = Grade_Value;
        await context.SaveChangesAsync();
    }

    public void Update_importantword_ByWord(ImportantWord importantWord, string Word)
    {
        importantWord.Word = Word;
        context.SaveChanges();
    }

    public void Update_language_ByName(Language language, string Name)
    {
        language.Name = Name;
        context.SaveChanges();
    }

    public void Update_game_ByName(Game game, string Name)
    {
        game.Name = Name;
        context.SaveChanges();
    }
    public void Update_game_BySerie(Game game, int Serie)
    {
        game.Serie = Serie;
        context.SaveChanges();
    }
    public void Update_game_ByYear(Game game, int Year)
    {
        game.Year = Year;
        context.SaveChanges();
    }

    public void Update_own_ByGame(Own own, string Game)
    {
        own.Game = Game;
        context.SaveChanges();
    }
    public void Update_own_ByShop(Own own, int Shop)
    {
        own.Shop = Shop;
        context.SaveChanges();
    }
    public void Update_own_ByPrice(Own own, int Price)
    {
        own.Price = Price;
        context.SaveChanges();
    }
    public void Update_own_ByDate(Own own, string Date)
    {
        own.Date = Date;
        context.SaveChanges();
    }

    public void Update_ownlistgame_ById_Game(OwnListGame ownListGame, int Id_Game)
    {
        ownListGame.Id_Game = Id_Game;
        context.SaveChanges();
    }
    public void Update_ownlistgame_ByType(OwnListGame ownListGame, int Type)
    {
        ownListGame.Type = Type;
        context.SaveChanges();
    }
    public void Update_ownlistgame_ByID_Own(OwnListGame ownListGame, int ID_Own)
    {
        ownListGame.ID_Own = ID_Own;
        context.SaveChanges();
    }

    public void Update_platform_ByDevice(Platform platform, string Device)
    {
        platform.Device = Device;
        context.SaveChanges();
    }
    public void Update_platform_ByEmulator(Platform platform, string Emulator)
    {
        platform.Emulator = Emulator;
        context.SaveChanges();
    }
    public void Update_platform_ByVersion(Platform platform, string Version)
    {
        platform.Version = Version;
        context.SaveChanges();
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
        context.SaveChanges();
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
        context.SaveChanges();
    }
}
