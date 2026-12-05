using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Repository;

public class Get_List_Repository(DBContext context, IWhere_func whereFunc, IGroupBy_func groupbyFunc, ISelect_func selectFunc, IJoin_func joinFunc) : IGet_List_Repository
{
    public List<CountryPublisherCount> GetCountriesWithPublishersCount(int minPublishers)
    {
        return (from country in context.Country
                join company in context.Company
                    on country.ID equals company.Country
                join developerPublisher in context.DeveloperAndPublisher
                    on company.ID equals developerPublisher.Id_Company
                where developerPublisher.Type == 1
                group developerPublisher by country into groupedData
                select new CountryPublisherCount
                {
                    Country = groupedData.Key,
                    PublisherCount = groupedData.Count()
                })
                .Where(c => c.PublisherCount >= minPublishers)
                .ToList();
    }

    public List<CountryDeveloperCount> GetCountriesWithDevelopersCount(int minDevelopers)
    {
        IQueryable<Country> query = context.Country;
        IQueryable<CountryCompany> countryCompany = joinFunc.JoinCountryCompany(query, context.Company);
        IQueryable<CountryDeveloperPublisher> countryDeveloperPublisher = joinFunc.JoinDeveloperPublisher(countryCompany, context.DeveloperAndPublisher);
        IQueryable<CountryDeveloperPublisher> res = whereFunc.FilterCountryDeveloperPublisherByDeveloperPublisherType(countryDeveloperPublisher);
        IQueryable<IGrouping<Country, CountryDeveloperPublisher>> rrr = groupbyFunc.GroupCountryDeveloperPublisherByCountry(res);
        IQueryable<CountryDeveloperCount> rr = selectFunc.SelectCountryDeveloperCount(rrr);
        IQueryable<CountryDeveloperCount> r = whereFunc.FilterCountryDeveloperCountByDeveloperCount(rr, minDevelopers);

        return r.ToList();
    }

    public List<PlayerGradeCount> GetGradeWithGameCountByPlayer(int player)
    {
        IQueryable<Grade> query = context.Grade;
        query = whereFunc.FilterGradeByPlayer(query, player);
        IQueryable<IGrouping<int, Grade>>? groupedQuery = groupbyFunc.GroupGradeByGrade_Value(query);
        IQueryable<PlayerGradeCount> r = selectFunc.SelectPlayerGradeCount(groupedQuery);
        return r.OrderBy(data => data.Grade).ToList();
    }

    public List<PlatformInfoCount> GetPlatformWithGameCountByPlayer()
    {
        IQueryable<IGrouping<PlatformGroupKey, PlatformGamePlatform>>? query = context.Platform
                .Join(context.GamePlatform,
                    platform => platform.ID,
                    gameplatform => gameplatform.Platform,
                    (platform, gameplatform) => new PlatformGamePlatform { Platform = platform, GamePlatform = gameplatform })
                .GroupBy(data => new PlatformGroupKey { ID = data.Platform.ID, Device = data.Platform.Device, Emulator = data.Platform.Emulator, Version = data.Platform.Version });
        IQueryable<PlatformInfoCount> query2 = selectFunc.SelectPlatformInfoCount(query);
        return query2.ToList();
    }

    public List<PlatformInfoCount> GetPlatformWithGameCountByPlayerByDeviceType()
    {
        IQueryable<IGrouping<string, PlatformGamePlatform>> query = context.Platform
            .Join(context.GamePlatform,
                platform => platform.ID,
                gameplatform => gameplatform.Platform,
                (platform, gameplatform) => new PlatformGamePlatform
                {
                    Platform = platform,
                    GamePlatform = gameplatform
                })
            .GroupBy(data => data.Platform.Device_Type);

        IQueryable<PlatformInfoCount> query2 = query.Select(group => new PlatformInfoCount
        {
            PlatformInfo = new Platform
            {
                Device_Type = group.Key
            },
            Count = group.Count()
        });

        return query2.ToList();
    }

    public List<Game> GetTable_game()
    {
        return context.Game.ToList();
    }

    public List<Shop> GetTable_shop()
    {
        return context.Shop.ToList();
    }

    public List<Currency> GetTable_currency()
    {
        return context.Currency.ToList();
    }

    public List<Language> GetTable_language()
    {
        return context.Language.ToList();
    }

    public List<YearGameCount> GetOneDecadeWithGameCount(int decade)
    {
        IQueryable<Game> query = context.Game;
        query = whereFunc.FilterListGameByDecade(query, decade);
        IQueryable<IGrouping<int, Game>>? groupedQuery = groupbyFunc.GroupGameByYear(query);
        IQueryable<YearGameCount>? result = selectFunc.SelectYearandGameCount(groupedQuery);
        return result.ToList();
    }

    IEnumerable<IGrouping<int, GameWithYearandGrade>> SortGroupedGamesByKey(IEnumerable<IGrouping<int, GameWithYearandGrade>> query)
    {
        return query.OrderBy(group => group.Key);
    }


    public List<DecadeGameCount> GetDecadesWithGameCount()
    {
        IQueryable<Game> query = context.Game;
        IQueryable<GameWithYearandGrade>? result = selectFunc.SelectGameWithYearandGrade(query);
        List<GameWithYearandGrade>? gamesWithGrades = result.AsEnumerable().ToList();
        IEnumerable<IGrouping<int, GameWithYearandGrade>>? groupedGames = groupbyFunc.GroupListOfGameWithYearandGradeByYear(gamesWithGrades);
        var r = SortGroupedGamesByKey(groupedGames);
        IEnumerable<DecadeGameCount>? res = selectFunc.SelectDecadeGameCount(r);
        return res.ToList();
    }

    public async Task<List<Achievement>> GetAchievementsById_GameandPlayer_Async(int id_game, int player)
    {
        IQueryable<Achievement> query = context.Achievement;
        query = whereFunc.FilterAchievementById_GameandPlayer(query, id_game, player);
        return await query.ToListAsync();
    }

    public async Task<List<AchievementPercentInShopWithShopName>> GetAchievementsinshopById_GameandPlayer_Async(int id_game, int player)
    {
        IQueryable<AchievementPercentInShop> query = context.AchievementPercentInShop;
        query = whereFunc.FilterAchievementinshopById_GameandPlayer(query, id_game, player);
        return await query.Join(
            context.Shop,
            a => a.ShopId,
            s => s.Id,
            (a, s) => new AchievementPercentInShopWithShopName
            {
                ID = a.ID,
                GameId = a.GameId,
                PlayerId = a.PlayerId,
                Shop = s.Name,
                Amount = a.Amount
            }).ToListAsync();
    }

    public async Task<List<AchievementPercentInGame>> GetAchievementsingameById_GameandPlayer_Async(int id_game, int player)
    {
        IQueryable<AchievementPercentInGame> query = context.AchievementPercentInGame;
        query = whereFunc.FilterAchievementingameById_GameandPlayer(query, id_game, player);
        return await query.ToListAsync();
    }

    public async Task<List<AchievementHighDifficulty>> GetAchievementshighdifficultyById_GameandPlayer_Async(int id_game, int player)
    {
        IQueryable<AchievementHighDifficulty> query = context.AchievementHighDifficulty;
        query = whereFunc.FilterAchievementshighdifficultyById_GameandPlayer(query, id_game, player);
        return await query.ToListAsync();
    }

    public async Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player)
    {
        IQueryable<DLC> query = context.DLC;
        query = whereFunc.FilterDLCById_GameandPlayer(query, id_game, player);
        return await query.ToListAsync();
    }

    public async Task<List<IdAndValue>> GetDevelopersById_Game_Async(int id_game)
    {
        IQueryable<DeveloperAndPublisher> query = context.DeveloperAndPublisher;
        IQueryable<DeveloperAndPublisher> query2 = whereFunc.FilterDeveloperAndPublisherById_GameandType(query, id_game, 1);
        var query3 = query2.Join(
            context.Company,
            dp => dp.Id_Company,
            c => c.ID,
            (dp, c) => new
            {
                dp,
                c
            }
        );
        return await query3.Join(
                    context.Country,
                    x => x.c.Country,
                    c => c.ID,
                    (x, c) => new IdAndValue { 
                        id = x.dp.Id,
                        value = x.c.Name + " (" + c.Name + ")"
                    }
                ).ToListAsync();
    }

    public async Task<List<IdAndValue>> GetPublishersById_Game_Async(int id_game)
    {
        IQueryable<DeveloperAndPublisher> query = context.DeveloperAndPublisher;
        IQueryable<DeveloperAndPublisher> r = whereFunc.FilterDeveloperAndPublisherById_GameandType(query, id_game, 2);
        var query3 = r.Join(
            context.Company,
            dp => dp.Id_Company,
            c => c.ID,
            (dp, c) => new
            {
                dp,
                c
            }
        );
        return await query3.Join(
            context.Country,
            x => x.c.Country,
            c => c.ID,
            (x, c) => new IdAndValue { 
                id = x.dp.Id,
                value = x.c.Name + " (" + c.Name + ")"
            }
        ).ToListAsync();
    }

    public async Task<List<IdAndValue>> GetLanguagesById_Game_Async(int id_game)
    {
        IQueryable<GameLanguage> query = context.GameLanguage;
        IQueryable<GameLanguage> r = whereFunc.FilterGameLanguageByGame_ID(query, id_game);
        return await r
            .Join(
                context.Language,
                dp => dp.Language_Id,
                c => c.ID,
                (dp, c) => new IdAndValue {
                    id = dp.ID,
                    value = c.Name
                }
            )
            .ToListAsync();
    }

    public IQueryable<GameGroupedByYearWithGotySign> SelectGameGroupedByYearWithGotySign(IQueryable<GameGradeGotyDto> query)
    {
        return query.Select(g => new GameGroupedByYearWithGotySign
        {
            Name = g.Name,
            Year = g.Year,
            Grade = g.FirstGrade != null && g.FirstGrade.Grade_Value != 0 ? "" : "*B*Y*",
            Player = g.Goty != null ? g.Goty.Player : (int?)null,
            GotyStatus = g.Goty != null
                ? g.Goty.Status == 1
                    ? "*G*Y*"
                    : g.Goty.Status == 2
                        ? "*Y*Y*"
                        : g.Goty.Status == 3
                            ? "*R*Y*"
                            : ""
                : ""
        });
    }

    public IQueryable<IGrouping<int, GameGroupedByYearWithGotySign>> GroupGradeByGrade_Value(IQueryable<GameGroupedByYearWithGotySign> query)
    {
        return query.GroupBy(g => g.Year);
    }

    public Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId)
    {
        IQueryable<Game> query = context.Game;
        IQueryable<GameGradeGotyDto> query2 = selectFunc.SelectGameGradeGotyDto(query, userId);
        IQueryable<GameGradeGotyDto> query3 = whereFunc.FilterGameGradeGotyDtoByTwoYear(query2);
        IQueryable<GameGroupedByYearWithGotySign> query4 = SelectGameGroupedByYearWithGotySign(query3);
        IQueryable<IGrouping<int, GameGroupedByYearWithGotySign>> query5 = GroupGradeByGrade_Value(query4);

        return query5
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Grade != ""
                    ? x.Grade + x.Name
                    : !string.IsNullOrEmpty(x.GotyStatus)
                        ? x.GotyStatus + x.Name
                        : x.Name
                ).ToArray()
            );
    }

    public string[] GetArrayGamesByYearWithGotySign(int userId, int choosed_year)
    {
        IQueryable<Game> query = context.Game;
        IQueryable<GameGradeGotyDto> sel = selectFunc.SelectGameGradeGotyDto(query, userId);
        IQueryable<GameGradeGotyDto> wh = whereFunc.FilterGameGradeGotyDtoByOneYear(sel, choosed_year);
        return wh
            .Select(g => new
            {
                g.Name,
                GradePrefix = g.FirstGrade != null && g.FirstGrade.Grade_Value != 0 ? "" : "*B*Y*",
                GotyPrefix = g.Goty != null
                    ? g.Goty.Status == 1
                        ? "*G*Y*"
                        : g.Goty.Status == 2
                            ? "*Y*Y*"
                            : g.Goty.Status == 3
                                ? "*R*Y*"
                                : ""
                    : ""
            })
            .Select(g =>
                (g.GradePrefix != "" ? g.GradePrefix : g.GotyPrefix) + g.Name
            )
            .ToArray();
    }

    public Task<List<CatalogModel>> GetGamesWithDetailsAsync()
    {
        return context.Game
            .AsNoTracking()
            .Select(g => new CatalogModel
            {
                Id = g.Id,
                Name = g.Name,
                Serie = g.Serie,
                Year = g.Year,
                ImagePath = g.Id,

                Count = context.CountWalkthrough
                    .Where(cw => cw.Id_Game == g.Id)
                    .Select(cw => cw.Value)
                    .FirstOrDefault(),
                
                HasOpenWannaReplayEntry = false,

                HasOpenWishListEntry = false
            })
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<List<CatalogModel>> GetGamesWithDetailsAsync(int userId)
    {
        return context.Game
            .AsNoTracking()
            .Select(g => new CatalogModel
            {
                Id = g.Id,
                Name = g.Name,
                Serie = g.Serie,
                Year = g.Year,
                ImagePath = g.Id,

                Count = context.CountWalkthrough
                    .Where(cw => cw.Id_Game == g.Id)
                    .Select(cw => cw.Value)
                    .FirstOrDefault(),

                HasOpenWannaReplayEntry = context.WannaReplayGame.Any(x =>
                    x.Id_Game == g.Id &&
                    x.Player == userId &&
                    x.Status == "Open"),

                HasOpenWishListEntry = context.WishList.Any(x =>
                    x.Id_Game == g.Id &&
                    x.Player == userId &&
                    x.Status == "Open"),
                
                HasOpenAchievementPercentInShopEntry = context.AchievementPercentInShop.Any(x =>
                    x.GameId == g.Id &&
                    x.PlayerId == userId)
            })
            .ToListAsync();
    }

    public async Task<List<CatalogModel2>> GetGamesWithDetailsAsyncNew(int userId)
    {
        IQueryable<CatalogModel2>? query =
            from g in context.Game

            join olg in context.OwnListGame
                on g.Id equals olg.Id_Game into olgGroup
            from olg in olgGroup.DefaultIfEmpty()

            join o in context.Own
                on olg.ID_Own equals o.Id into oGroup
            from o in oGroup.DefaultIfEmpty()

            join cw in context.CountWalkthrough
                on g.Id equals cw.Id_Game into cwGroup
            from cw in cwGroup.DefaultIfEmpty()

            group new { o, cw } by new
            {
                g.Id,
                g.Name,
                g.Serie,
                g.Year
            }
            into grp

            select new CatalogModel2
            {
                Id = grp.Key.Id,
                Name = grp.Key.Name,
                Serie = grp.Key.Serie,
                Year = grp.Key.Year,
                ImagePath = grp.Key.Id,
                Count = grp.Where(x => x.cw.Id_Game == grp.Key.Id).Select(x => x.cw != null ? x.cw.Value : 0).FirstOrDefault(),

                Epic = grp.Any(x => x.o != null && x.o.Shop == 5 && x.o.Player == userId) ? "+" : "-",
                Steam = grp.Any(x => x.o != null && x.o.Shop == 6 && x.o.Player == userId) ? "+" : "-",
                Uplay = grp.Any(x => x.o != null && x.o.Shop == 7 && x.o.Player == userId) ? "+" : "-",

                Grade = context.Grade
                        .Where(q => q.Id_Game == grp.Key.Id && q.Player == userId)
                        .Select(q => q.Grade_Value)
                        .FirstOrDefault()
            };

        return await query.ToListAsync();
    }

    public List<CompanyDto> GetListOfCompanies()
    {
        IQueryable<Company> query = context.Company;
        IQueryable<CompanyDto> r = selectFunc.SelectCompanyDto(query);

        return r.OrderBy(x => x.name).ToList();
    }

    public List<PlatformDto> GetListOfPlatforms()
    {
        IQueryable<Platform> query = context.Platform;
        IQueryable<PlatformDto> r = selectFunc.SelectPlatformDto(query);

        return r.ToList();
    }

    public List<ShopDto> GetListOfShops()
    {
        IQueryable<Shop> query = context.Shop;
        IQueryable<ShopDto> r = selectFunc.SelectShopDto(query);

        return r.ToList();
    }

    public async Task<List<CatalogModel>> GetReplayGames_Async(int player)
    {
        IQueryable<Game> query = context.Game;
        query = whereFunc.FilterListGameByPlayerandOpenStatusForReplay(query, player);
        IQueryable<CatalogModel>? res = selectFunc.SelectCatalogModel(query);
        return await res.ToListAsync();
    }

    public async Task<IEnumerable<Card>> GetCardsForChange_Async(int player)
    {
        List<Card>? cards = await (from grade in context.Grade
            join game in context.Game on grade.Id_Game equals game.Id
            where grade.Player == player && grade.Grade_Value != 0
            select new Card
            {
                Id = grade.Id,
                Id_Game = grade.Id_Game,
                Player = grade.Player,
                Line = grade.Grade_Value,
                Name = game.Name,
                Fullname = game.Name
            }).ToListAsync();

        List<GroupWithGames>? groups = await (
            from crg in context.CustomRatingGroup
            where crg.Player == player
            select new GroupWithGames
            {
                GroupId = crg.ID,
                Name = crg.Name,
                Player = crg.Player,
                Grade = crg.GradeOfGroup,
                GameIds = context.CustomRatingGroupListGame
                    .Where(x => x.CustomRatingGroupId == crg.ID)
                    .Select(x => x.GameId)
                    .ToList()
            }
        ).ToListAsync();

        HashSet<int>? gameIdsInGroups = groups.SelectMany(g => g.GameIds).ToHashSet();

        cards = cards
            .Where(c => !gameIdsInGroups.Contains(c.Id_Game))
            .ToList();

        Dictionary<int, string>? gameNamesDict = await context.Game
            .ToDictionaryAsync(g => g.Id, g => g.Name);

        foreach (GroupWithGames? group in groups)
        {
            cards.Add(new Card
            {
                Id = -group.GroupId,
                Id_Game = -group.GroupId,
                Player = group.Player,
                Line = group.Grade,
                Name = $"Группа: {group.Name}",
                Fullname = string.Join(", ",
                    group.GameIds.Select(id =>
                        gameNamesDict.TryGetValue(id, out var gameName)
                            ? gameName
                            : $"#{id}"
                    )
                )
            });
        }

        var abb = context.Abbreviation.ToList();

        foreach (var card in cards)
        {
            foreach (var a in abb)
            {
                if (card.Name.Contains(a.Original.Trim()))
                {
                    card.Name = card.Name.Replace(a.Original.Trim(), a.Value);
                    break;
                }
            }
        }
        return cards;
    }

    public async Task<IEnumerable<Card>> GetCardsForChange_Async(int player, int grade_Value)
    {
        List<Card>? cards = await (from grade in context.Grade
            join game in context.Game on grade.Id_Game equals game.Id
            where grade.Player == player && grade.Grade_Value == grade_Value
            select new Card
            {
                Id = grade.Id,
                Id_Game = grade.Id_Game,
                Player = grade.Player,
                Line = grade.Grade_Value,
                Name = game.Name,
                Fullname = game.Name
            }).ToListAsync();

        var groups = await (
            from crg in context.CustomRatingGroup
            where crg.Player == player && crg.GradeOfGroup == grade_Value
            select new GroupWithGames
            {
                GroupId = crg.ID,
                Name = crg.Name,
                Player = crg.Player,
                Grade = crg.GradeOfGroup,
                GameIds = context.CustomRatingGroupListGame
                    .Where(x => x.CustomRatingGroupId == crg.ID)
                    .Select(x => x.GameId)
                    .ToList()
            }
        ).ToListAsync();

        HashSet<int>? gameIdsInGroups = groups.SelectMany(g => g.GameIds).ToHashSet();

        cards = cards
            .Where(c => !gameIdsInGroups.Contains(c.Id_Game))
            .ToList();

        Dictionary<int, string>? gameNamesDict = await context.Game
            .ToDictionaryAsync(g => g.Id, g => g.Name);

        foreach (var group in groups)
        {
            cards.Add(new Card
            {
                Id = -group.GroupId,
                Id_Game = -group.GroupId,
                Player = group.Player,
                Line = group.Grade,
                Name = $"Group: {group.Name}",
                Fullname = string.Join(", ",
                    group.GameIds.Select(id =>
                        gameNamesDict.TryGetValue(id, out var gameName)
                            ? gameName
                            : $"#{id}"
                    )
                )
            });
        }

        List<Abbreviation>? abb = context.Abbreviation.ToList();
// 38-39 46-49
        foreach (var card in cards)
        {
            foreach (var a in abb)
            {
                if (card.Name.Contains(a.Original.Trim()))
                {
                    card.Name = card.Name.Replace(a.Original.Trim(), a.Value.Trim());
                    break;
                }
            }
        }

        return cards;
    }

    public async Task<List<GameWithPlatform>> GetById_Game_gameplatform_and_platform_and_Player_Async(int id_game, int userId)
    {
        var query = context.GamePlatform
            .Where(gp => gp.Id_Game == id_game && gp.PlayerId == userId)
            .Join(
                context.Platform,
                gp => gp.Platform,
                p => p.ID,
                (gp, p) => new GameWithPlatform
                {
                    Id = gp.Id,
                    Device = p.Device,
                    Emulator = p.Emulator,
                    Version = p.Version
                }
            );
        return await query.ToListAsync();
    }

    public async Task<List<OwnDetails>> GetByGameId_and_UserId_owngame_and_own_Async(int id_game, int userId)
    {
        var query = context.OwnListGame
            .Join(
                context.Own,
                og => og.ID_Own,
                o => o.Id,
                (og, o) => new { og, o }
            )
            .Join(
                context.Player,
                p => p.o.Player,
                pl => pl.Id,
                (p, pl) => new { p, pl }
            )
            .Join(
                context.Shop,
                ppl => ppl.p.o.Shop,
                s => s.Id,
                (ppl, s) => new { ppl, s }
            )
            .Join(
                context.Currency,
                ppl => ppl.ppl.p.o.Currency,
                c => c.Id,
                (ppl, c) => new { ppl, c }
            )
            .Where(c => c.ppl.ppl.p.og.Id_Game == id_game && c.ppl.ppl.p.o.Player == userId)
            .Select(x => new OwnDetails()
            {
                id = x.ppl.ppl.p.og.Id,
                game = x.ppl.ppl.p.o.Game,
                shop = x.ppl.s.Name,
                price = x.ppl.ppl.p.o.Price,
                currency = x.c.Name,
                date = x.ppl.ppl.p.o.Date
            }
            );
        return await query.ToListAsync();
    }


    public List<GameShopInfo> Ownership_ModelRet()
    {
        IQueryable<IGrouping<Id_and_Name, GameOwnData>>? query = context.Game
            .GroupJoin(
                context.OwnListGame,
                g => g.Id,
                olg => olg.Id_Game,
                (g, olgGroup) => new { g, olgGroup }
            )
            .SelectMany(
                x => x.olgGroup.DefaultIfEmpty(),
                (x, olg) => new { x.g, olg }
            )
            .GroupJoin(
                context.Own.Where(o => o.Player == 2),
                x => x.olg.ID_Own,
                o => o.Id,
                (x, oGroup) => new { x.g, oGroup }
            )
            .SelectMany(
                x => x.oGroup.DefaultIfEmpty(),
                (x, o) => new GameOwnData
                {
                    Game = x.g,
                    Own = o
                }
            )
            .GroupBy(x => new Id_and_Name
            {
                Id = x.Game.Id,
                Name = x.Game.Name
            });

        IEnumerable<GameShopInfo>? result = selectFunc.SelectGameShopInfo(query);

        return result.ToList();
    }

    public List<IDictionary<string, object>> Game_ModelRetCropped()
    {
        return new List<IDictionary<string, object>>(context.Game.Select((e) => new Dictionary<string, object>
        {
            { "Id", e.Id },
            { "Value", e.Name }
        }).ToList());
    }

    public List<IDictionary<string, object>> Own_ModelRetCropped()
    {
        return new List<IDictionary<string, object>>(context.Own.Select((e) => new Dictionary<string, object>
        {
            { "Id", e.Id },
            { "Value", e.Game + " in " + e.Shop + " (" + e.Player + ")" }
        }).ToList());
    }


    public List<WishList> GetTable_Wishlist_ByPlayer(int player)
    {
        IQueryable<WishList> query = context.WishList;
        query = whereFunc.FilterWishListByPlayer(query, player);
        return query.ToList();
    }

    public async Task<List<WalkthroughStatsDto>> GetWalkthroughStatsAsync(int gameId)
    {
        var data = await (
            from cw in context.CountWalkthrough
            join cp in context.CountPlayer
                on cw.Id equals cp.CountId
            where cw.Id_Game == gameId
            select new
            {
                cw.Id,
                cw.Type,
                cw.Value,
                cp.Player
            }
        ).ToListAsync();

        var walkthroughs = data
            .GroupBy(x => new { x.Id, x.Type, x.Value })
            .Select(g => new
            {
                g.Key.Type,
                g.Key.Value,
                Players = g.Select(x => x.Player)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList()
            })
            .ToList();

        return walkthroughs
            .GroupBy(x => new
            {
                x.Type,
                Players = string.Join(",", x.Players)
            })
            .Select(g => new WalkthroughStatsDto
            {
                Type = g.Key.Type,
                Players = g.First().Players,
                Count = g.Sum(x => x.Value)
            })
            .OrderBy(x => x.Type)
            .ThenBy(x => string.Join(",", x.Players))
            .ToList();
    }
}

public class GameGroupedByYearWithGotySign
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Grade { get; set; } = string.Empty;
    public int? Player { get; set; }
    public string GotyStatus { get; set; } = string.Empty;
}