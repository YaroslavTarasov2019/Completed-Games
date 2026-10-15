using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Repository;

public class Add_To_DataBase(DBContext context) : IAdd_To_DataBase
{
    public void Add<TEntity>(TEntity entity) where TEntity : class
    {
        context.Set<TEntity>().Add(entity);
        context.SaveChanges();
    }

    public void Add_To(TableRow model)
    {
        switch(model.Table){
            case "grade":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new Grade
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Player = Convert.ToInt32(model.Value2),
                        Grade_Value = Convert.ToInt32(model.Value3)
                    });
                break;
            case "country":
                Add(new Country
                    {
                        Name = model.Value1
                    });
                break;
            case "Game":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new Game
                    {
                        Name = model.Value1,
                        Serie = Convert.ToInt32(model.Value2),
                        Year = Convert.ToInt32(model.Value3)
                    });
                break;
            case "countWalkthrough":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new CountWalkthrough
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Value = Convert.ToInt32(model.Value2),
                        Type = model.Value3
                    });
                break;
            case "achievement":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new Achievement
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Player = Convert.ToInt32(model.Value2),
                        Text = model.Value3,
                    });
                break;
            case "achievementinshop":
                if (model.Value2 == null || model.Value3 == null || model.Value4 == null) return;
                Add(new AchievementPercentInShop()
                    {
                        GameId = Convert.ToInt32(model.Value1),
                        PlayerId = Convert.ToInt32(model.Value2),
                        ShopId = Convert.ToInt32(model.Value3),
                        Amount = Convert.ToInt32(model.Value4)
                    });
                break;
            case "achievementingame":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new AchievementPercentInGame()
                    {
                        GameId = Convert.ToInt32(model.Value1),
                        Player = Convert.ToInt32(model.Value2),
                        Amount = Convert.ToInt32(model.Value3),
                    });
                break;
            case "achievementhighdifficulty":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new AchievementHighDifficulty()
                    {
                        GameId = Convert.ToInt32(model.Value1),
                        Player = Convert.ToInt32(model.Value2),
                        DifficultyName = model.Value3,
                    });
                break;
            case "language":
                Add(new Language
                    {
                        Name = model.Value1
                    });
                break;
            case "serie":
                Add(new Serie
                    {
                        Value = model.Value1
                    });
                break;
            case "importantWord":
                Add(new ImportantWord
                    {
                        Word = model.Value1
                    });
                break;
            case "developerandpublisher":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new DeveloperAndPublisher
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Type = Convert.ToInt32(model.Value2),
                        Id_Company = Convert.ToInt32(model.Value3)
                    });
                break;
            case "dlc":
                if (model.Value2 == null || model.Value3 == null || model.Value4 == null) return;
                Add(new DLC
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Player = Convert.ToInt32(model.Value2),
                        Name = model.Value3,
                        Count = Convert.ToInt32(model.Value4)
                    });
                break;
            case "gameplatform":
                if (model.Value2 == null) return;
                Add(new GamePlatform
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Platform = Convert.ToInt32(model.Value2),
                        PlayerId = Convert.ToInt32(model.Value3)
                    });
                break;
            case "own":
                if (model.Value2 == null || model.Value3 == null || model.Value4 == null || model.Value5 == null || model.Value6 == null) return;
                Add(new Own
                    {
                        Game = model.Value1,
                        Shop = Convert.ToInt32(model.Value2),
                        Price = Convert.ToDouble(model.Value3),
                        Date = model.Value4,
                        Player = Convert.ToInt32(model.Value5),
                        Currency = Convert.ToInt32(model.Value6)
                    });
                break;
            case "ownListGame":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new OwnListGame
                    {
                        Id_Game = Convert.ToInt32(model.Value1),
                        Type = Convert.ToInt32(model.Value2),
                        ID_Own = Convert.ToInt32(model.Value3)
                    });
                break;
            case "comment":
                if (model.Value2 == null) return;
                Add(new Comment
                    {
                        Text = model.Value1,
                        Date = model.Value2
                    });
                break;
            case "platform":
                if (model.Value2 == null || model.Value3 == null) return;
                Add(new Platform
                    {
                        Device = model.Value1,
                        Emulator = model.Value2,
                        Version = model.Value3
                    });
                break;
            case "setting":
                if (model.Value2 == null) return;
                Add(new Setting
                    {
                        Property = model.Value1,
                        Value = model.Value2
                    });
                break;
            case "company":
                if (model.Value2 == null) return;
                Add(new Company
                    {
                        Name = model.Value1,
                        Country = Convert.ToInt32(model.Value2)
                    });
                break;
            case "gamelanguage":
                if (model.Value2 == null) return;
                Add(new GameLanguage
                    {
                        Game_ID = Convert.ToInt32(model.Value1),
                        Language_Id = Convert.ToInt32(model.Value2)
                    });
                break;
        }
    }

    public void Add_To_gameOfTheYear(int id_game, int player, int status)
    {
        Add(new GameOfTheYear
        {
            Id_Game = id_game,
            Player = player,
            Status = status
        });
    }

    public async Task Add_To_own_and_ownlistgame(string name, int shopId, double price, string date, int playerId, int currencyId, int id_game, int typeId)
    {
        var own = new Own
        {
            Game = name,
            Shop = shopId,
            Price = price,
            Date = date,
            Player = playerId,
            Currency = currencyId
        };

        try
{
    context.Own.Add(own);
    await context.SaveChangesAsync();
}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
    throw;
}

        var ownListGame = new OwnListGame()
        {
            Id_Game = id_game,
            Type = typeId,
            ID_Own = own.Id
        };

        context.OwnListGame.Add(ownListGame);
        await context.SaveChangesAsync();
    }

    public void Add_To_countPlayer(int id_count, int player)
    {
        Add(new CountPlayer
        {
            CountId = id_count,
            Player = player
        });
    }

    public CountWalkthrough Add_To_countWalkthrough_with_return(int gameId, int value, string type)
    {
        var entity = new CountWalkthrough
        {
            Id_Game = gameId,
            Value = value,
            Type = type
        };

        context.CountWalkthrough.Add(entity);
        context.SaveChanges();

        return entity;
    }

    public void Add_To_wannaReplayGame(int id_game, int player, string status)
    {
        Add(new WannaReplayGame
        {
            Id_Game = id_game,
            Player = player,
            Status = status
        });
    }

    public void Add_To_wishList(int id_game, int player, string status)
    {
        Add(new WishList
        {
            Id_Game = id_game,
            Player = player,
            Status = status
        });
    }

    public void Add_To_customRatingGroup(string name, int player, int gradeOfGroup)
    {
        Add(new CustomRatingGroup
        {
            Name = name,
            Player = player,
            GradeOfGroup = gradeOfGroup
        });
    }

    public void Add_To_customRatingGroupListGame(int gameId, int customRatingGroupId)
    {
        Add(new CustomRatingGroupListGame
        {
            GameId = gameId,
            CustomRatingGroupId = customRatingGroupId
        });
    }

    public void Add_To_commentforgame(int id_game, int player, string text, DateTime created_at, DateTime updated_at)
    {
        context.CommentForGame.Add(new CommentForGame
        {
            GameId = id_game,
            Player = player,
            Text = text,
            Created_At = created_at,
            Updated_At = updated_at
        });
        context.SaveChanges();
    }

    public void Add_To_news(DateTime date, int player, string text)
    {
        context.News.Add(new News
        {
            Date = date,
            Player = player,
            Text = text
        });
        context.SaveChanges();
    }

    public int Add_To_customRatingGroup_withReturnId(string name, int player, int gradeOfGroup)
    {
        var entity = new CustomRatingGroup
        {
            Name = name,
            Player = player,
            GradeOfGroup = gradeOfGroup
        };

        context.CustomRatingGroup.Add(entity);
        context.SaveChanges();

        return entity.ID;
    }

    public int Add_To_own_With_return(string game, int shop, double price, string date, int player, int currency)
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
        context.Own.Add(operation);
        context.SaveChanges();

        return operation.Id;
    }
}
