using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services;

public class DetailsService(
    IAdd_To_DataBase add_To_DataBase,
    IGet_List_Repository get_List_Repository,
    IGet_One_Repository get_One_Repository,
    IUpdate_Repository update_Repository,
    ISum_Repository sum_Repository,
    IDelete_From_Repository delete_From_Repository
    ) : IDetailsService
{
    public void AddDeveloperToGame(SubmitDeveloperDto data)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "developerandpublisher", Value1= data.GameId.ToString(), Value2= 1.ToString(), Value3= data.NewDeveloperId.ToString(), Value4= null, Value5= null, Value6= null });
    }

    public void AddPublisherToGame(SubmitPublisherDto data)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "developerandpublisher", Value1= data.GameId.ToString(), Value2= 2.ToString(), Value3= data.NewPublisherId.ToString(), Value4= null, Value5= null, Value6= null } );
    }

    public async Task<GameDetailsDto?> GetGameDetailsAsync(int id, int userId)
    {
        var game = await get_One_Repository.FindById_Game_game_Async(id);
        if (game == null) return null;

        return new GameDetailsDto
        {
            id = game!.Id,
            name = game!.Name,
            serie = game!.Serie,
            year = game!.Year,
            image = game!.Id,
            count = sum_Repository.Sum_ById_Game_countWalkthrough(id),
            walkthroughStats = await get_List_Repository.GetWalkthroughStatsAsync(id),
            gradeY = (await get_One_Repository.GetById_GameandPlayer_grade_Async(id, 2))?.Grade_Value ?? 0,
            gradeD = (await get_One_Repository.GetById_GameandPlayer_grade_Async(id, 1))?.Grade_Value ?? 0,
            developers = await get_List_Repository.GetDevelopersById_Game_Async(id),
            publishers = await get_List_Repository.GetPublishersById_Game_Async(id),
            gameLanguages = await get_List_Repository.GetLanguagesById_Game_Async(id),
            dlcs = await get_List_Repository.GetDLCById_GameandPlayer_Async(id, userId),
            achievements = await get_List_Repository.GetAchievementsById_GameandPlayer_Async(id, userId),
            achievementsinshop = await get_List_Repository.GetAchievementsinshopById_GameandPlayer_Async(id, userId),
            achievementsingame = await get_List_Repository.GetAchievementsingameById_GameandPlayer_Async(id, userId),
            achievementshighdifficulty = await get_List_Repository.GetAchievementshighdifficultyById_GameandPlayer_Async(id, userId),
            platform = await get_List_Repository.GetById_Game_gameplatform_and_platform_and_Player_Async(id, userId),
            own = await get_List_Repository.GetByGameId_and_UserId_owngame_and_own_Async(id, userId),
        };
    }

    public async Task<int?> GetGradeAsync(int id, int userId)
    {
        var grade = await get_One_Repository
            .GetById_GameandPlayer_grade_Async(id, userId);

        return grade?.Grade_Value ?? 0;
    }

    public void Add_grade(int game_id, int grade, int playerId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "grade", Value1= game_id.ToString(), Value2= playerId.ToString(), Value3= grade.ToString(), Value4= null, Value5= null, Value6= null });
    }

    public void SubmitNewLanguage(SubmitLanguageDto data)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "gamelanguage", Value1= data.GameId.ToString(), Value2= data.NewLanguageId.ToString(), Value3= null, Value4= null, Value5= null, Value6= null });
    }

    public void SubmitNewPlatform(SubmitPlatformDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "gameplatform", Value1= data.GameId.ToString(), Value2= data.NewPlatformId.ToString(), Value3= userId.ToString(), Value4= null, Value5= null, Value6= null });
    }

    public async Task SubmitNewOwn(SubmitOwnDto data, int userId)
    {
        await add_To_DataBase.Add_To_own_and_ownlistgame(data.Name, data.ShopId, data.Price, data.Date, userId, data.CurrencyId, data.GameId, data.TypeId);
    }

    public void SubmitNewDLC(SubmitDLCDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "dlc", Value1= data.GameId.ToString(), Value2= userId.ToString(), Value3= data.Value.ToString(), Value4= 1.ToString(), Value5= null, Value6= null } );
    }

    public void SubmitNewAchievement(SubmitAchievementDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "achievement", Value1= data.GameId.ToString(), Value2= userId.ToString(), Value3= data.Value, Value4= null, Value5= null, Value6= null });
    }
    public void SubmitNewAchievementInShop(SubmitAchievementInShopDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "achievementinshop", Value1= data.GameId.ToString(), Value2= userId.ToString(), Value3= data.ShopId.ToString(), Value4= 100.ToString(), Value5= null, Value6= null });
    }
    public void SubmitNewAchievementInGame(SubmitAchievementInGameDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "achievementingame", Value1= data.GameId.ToString(), Value2= userId.ToString(), Value3= data.Value.ToString(), Value4= null, Value5= null, Value6= null });
    }
    public void SubmitNewAchievementHighDifficulty(SubmitAchievementHighDifficultyDto data, int userId)
    {
        add_To_DataBase.Add_To(new TableRow { Table= "achievementhighdifficulty", Value1= data.GameId.ToString(), Value2= userId.ToString(), Value3= data.Value, Value4= null, Value5= null, Value6= null });
    }

    public void SubmitNewCommentForGame(SubmitCommentForGameDto data)
    {
        DateTime dateTime = DateTime.Now;
        add_To_DataBase.Add_To_commentforgame(Convert.ToInt32(data.GameId), Convert.ToInt32(data.UserId), data.Value, dateTime, dateTime);
    }

    public async Task RemoveAchievementsInShop(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromAchievementInShop(data.ValueId);
    }
    
    public async Task RemoveDeveloper(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromDeveloperAndPublisher(data.ValueId);
    }

    public async Task RemovePublisher(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromDeveloperAndPublisher(data.ValueId);
    }

    public async Task RemoveLanguage(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromLanguage(data.ValueId);
    }

    public async Task RemovePlatform(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromPlatform(data.ValueId);
    }

    public async Task RemoveAchievements(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromAchievements(data.ValueId);
    }
    public async Task RemoveAchievementsInGame(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromAchievementsInGame(data.ValueId);
    }
    public async Task RemoveAchievementsHighDifficulty(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromAchievementsHighDifficulty(data.ValueId);
    }
    public async Task RemoveDLC(ValueDto data)
    {
        await delete_From_Repository
            .DeleteFromDLC(data.ValueId);
    }

    public List<CompanyDto> GetListOfCompanies()
    {
        return get_List_Repository.GetListOfCompanies();
    }

    public List<PlatformDto> GetListOfPlatforms()
    {
        return get_List_Repository.GetListOfPlatforms();
    }

    public List<ShopDto> GetListOfShops()
    {
        return get_List_Repository.GetListOfShops();
    }

    public void Add_To_wannaReplayGame(int id, int player)
    {
        add_To_DataBase.Add_To_wannaReplayGame(id, player, "OPEN");
    }

    public void Remove_From_wannaReplayGame(int id, int player)
    {
        WannaReplayGame? old_game_data = get_One_Repository.Get_wannaReplayGame_ById_GameandPlayerandStatus(id, player, "OPEN");
        if (old_game_data == null)
        {
            return;
        }
        update_Repository.Update_wannareplaygame_ByStatus(old_game_data, "CLOSE");
    }

    public void Remove_From_wishList(int id, int player)
    {
        WishList? old_game_data = get_One_Repository.Get_wishList_ById_GameandPlayerandStatus(id, player, "OPEN");
        if (old_game_data == null)
        {
            return;
        }
        update_Repository.Update_wishlist_ByStatus(old_game_data, "CLOSE");
    }

    public void Add_To_wishList(int id, int player)
    {
        add_To_DataBase.Add_To_wishList(id, player, "OPEN");
    }

    public WannaReplayGame? GetOne_wannaReplayGame_ById_GameandPlayer(int id_game, int player)
    {
        return get_One_Repository.Get_wannaReplayGame_ById_GameandPlayerandStatus(id_game, player, "OPEN");
    }

    public string GetCommentForGameByGameIdandUserId(int GameId, int UserId)
    {
        CommentForGame? comment = get_One_Repository.Get_commentforgame_ById_GameandPlayer(GameId, UserId);
        return comment?.Text ?? "";
    }

    public DLC? GetOne_dlc_ByDLC_Id(int dlc_id)
    {
        return get_One_Repository.Get_dlc_ByDLC_Id(dlc_id);
    }

    public Grade? GetOne_grade_ById_GameandPlayer(int id_game, int player)
    {
        return get_One_Repository.Get_grade_ById_GameandPlayer(id_game, player);
    }

    public CountWalkthrough? GetOne_countWalkthrough_ById_Game(int id_game, int UserId)
    {
        return get_One_Repository.Get_countWalkthrough_ById_Game(id_game, UserId);
    }

    public void Add_To_countWalkthrough_and_To_countPlayer(int GameId, int UserId)
    {
        CountWalkthrough obj = add_To_DataBase.Add_To_countWalkthrough_with_return(GameId, 1, "SINGLE");
        add_To_DataBase.Add_To_countPlayer(obj.Id, UserId);
    }

    public WishList? GetOne_wishList_ById_GameandPlayer(int id_game, int player)
    {
        return get_One_Repository.Get_wishList_ById_GameandPlayerandStatus(id_game, player, "OPEN");
    }

    public void Update_grade_Grade_Value(Grade grade, int newValue)
    {
        update_Repository.Update_grade_ByGrade_Value(grade, newValue);
    }

    public void Update_countWalkthrough_Value(CountWalkthrough countWalkthrough, int newValue)
    {
        update_Repository.Update_countwalkthrough_ByValue(countWalkthrough, newValue);
    }

    public void Update_dlc_Count(DLC dlc, int newValue)
    {
        update_Repository.Update_dlc_ByCount(dlc, newValue);
    }

    public void Add_string_to_news_now_changed_grade(int game_id, int grade, int playerId)
    {
        add_To_DataBase.Add_To_news(DateTime.Now, playerId, $"They changed grade to {grade} in game {game_id}");
    }

    public void Add_string_to_news_now_increase_count(int game_id, int playerId, int new_value)
    {
        add_To_DataBase.Add_To_news(DateTime.Now, playerId, $"They changed countWalkthrough to {new_value} from {new_value - 1} in game {game_id}");
    }

    public CountWalkthrough? GetWalkthrough(int gameId, string type, List<int> players)
    {
        return get_One_Repository.GetWalkthrough(gameId, type, players);
    }

    public void AddWalkthrough(int gameId, string type, List<int> players)
    {
        CountWalkthrough obj = add_To_DataBase.Add_To_countWalkthrough_with_return(
            gameId,
            1,
            type
        );

        foreach (int playerId in players.Distinct())
        {
            add_To_DataBase.Add_To_countPlayer(obj.Id, playerId);
        }
    }
}
