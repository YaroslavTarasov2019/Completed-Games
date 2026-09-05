using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IUpdate_Repository
    {
        void Update_achievement_ById_Game(Achievement achievement, int Id_Game);
        void Update_achievement_ByPlayer(Achievement achievement, int Player);
        void Update_achievement_ByText(Achievement achievement, string Text);

        void Update_currency_ByRateToSEK(Currency currency, decimal rate_to_sek);

        void Update_comment_ByText(Comment comment, string Text);
        void Update_comment_ByDate(Comment comment, string Date);

        void Update_company_ByName(Company company, string Name);
        void Update_company_ByCountry(Company company, int Country);

        void Update_country_ByName(Country country, string Name);

        void Update_countwalkthrough_ById_Game(CountWalkthrough countWalkthrough, int Id_Game);
        void Update_countwalkthrough_ByValue(CountWalkthrough countWalkthrough, int Value);

        void Update_developerandpublisher_ById_Game(DeveloperAndPublisher developerAndPublisher, int Id_Game);
        void Update_developerandpublisher_ByType(DeveloperAndPublisher developerAndPublisher, int Type);
        void Update_developerandpublisher_ById_Company(DeveloperAndPublisher developerAndPublisher, int Id_Company);

        void Update_dlc_ById_Game(DLC dLC, int Id_Game);
        void Update_dlc_ByPlayer(DLC dLC, int Player);
        void Update_dlc_ByName(DLC dLC, string Name);
        void Update_dlc_ByCount(DLC dLC, int Count);

        void Update_gamelanguage_ByGame_ID(GameLanguage gameLanguage, int Game_ID);
        void Update_gamelanguage_ByLanguage_Id(GameLanguage gameLanguage, int Language_Id);

        void Update_gameOfTheYear_ById_Game(GameOfTheYear gameOfTheYear, int Id_Game);
        void Update_gameOfTheYear_ByPlayer(GameOfTheYear gameOfTheYear, int Player);
        void Update_gameOfTheYear_ByStatus(GameOfTheYear gameOfTheYear, int Status);

        void Update_gameplatform_ById_Game(GamePlatform gamePlatform, int Id_Game);
        void Update_gameplatform_ByPlatform(GamePlatform gamePlatform, int Platform);

        void Update_grade_ById_Game(Grade grade, int Id_Game);
        void Update_grade_ByPlayer(Grade grade, int Player);
        void Update_grade_ByGrade_Value(Grade grade, int Grade_Value);
        Task Update_grade_ByGrade_Value_Async(Grade grade, int Grade_Value);

        void Update_importantword_ByWord(ImportantWord importantWord, string Word);

        void Update_language_ByName(Language language, string Name);

        void Update_game_ByName(Game Game, string Name);
        void Update_game_BySerie(Game Game, int Serie);
        void Update_game_ByYear(Game Game, int Year);

        void Update_own_ByGame(Own own, string Game);
        void Update_own_ByShop(Own own, int Shop);
        void Update_own_ByPrice(Own own, int Price);
        void Update_own_ByDate(Own own, string Date);

        void Update_ownlistgame_ById_Game(OwnListGame ownListGame, int Id_Game);
        void Update_ownlistgame_ByType(OwnListGame ownListGame, string Type);
        void Update_ownlistgame_ByID_Own(OwnListGame ownListGame, int ID_Own);

        void Update_platform_ByName(Platform platform, string Name);
        void Update_platform_ByEmulator(Platform platform, string Emulator);
        void Update_platform_ByVersion(Platform platform, string Version);

        void Update_serie_ByValue(Serie serie, string Value);

        void Update_setting_ByProperty(Setting setting, string Property);
        void Update_setting_ByValue(Setting setting, string Value);

        void Update_wannareplaygame_ById_Game(WannaReplayGame wannaReplayGame, int Id_Game);
        void Update_wannareplaygame_ByPlayer(WannaReplayGame wannaReplayGame, int Player);
        void Update_wannareplaygame_ByStatus(WannaReplayGame wannaReplayGame, string Status);

        void Update_wishlist_ById_Game(WishList wishList, int Id_Game);
        void Update_wishlist_ByPlayer(WishList wishList, int Player);
        void Update_wishlist_ByStatus(WishList wishList, string Status);
    }
}
