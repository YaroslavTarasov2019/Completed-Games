using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Repository
{
    public class Get_List_Repository : IGet_List_Repository
    {
        private readonly DBContext _context;
        private readonly IWhere_func _whereFunc;
        private readonly IGroupBy_func _groupbyFunc;
        private readonly ISelect_func _selectFunc;

        public Get_List_Repository(DBContext context, IWhere_func whereFunc, IGroupBy_func groupbyFunc, ISelect_func selectFunc)
        {
            _context = context;
            _whereFunc = whereFunc;
            _groupbyFunc = groupbyFunc;
            _selectFunc = selectFunc;
        }

        public List<CountryPublisherCount> GetCountriesWithPublishersCount(int minPublishers)
        {
            return (from country in _context.Country
                    join company in _context.company
                        on country.ID equals company.Country
                    join developerPublisher in _context.developerandpublisher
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

        IQueryable<CountryDeveloperPublisher> JoinDeveloperPublisher(IQueryable<CountryCompany> query, IQueryable<DeveloperAndPublisher> developerPublishers)
        {
            return query.Join(
                developerPublishers,
                x => x.Company.ID,
                dp => dp.Id_Company,
                (x, dp) => new CountryDeveloperPublisher
                {
                    Country = x.Country,
                    DeveloperPublisher = dp
                });
        }

        IQueryable<CountryCompany> JoinCountryCompany(IQueryable<Country> countries, IQueryable<Company> companies)
        {
            return countries.Join(
                companies,
                country => country.ID,
                company => company.Country,
                (country, company) => new CountryCompany
                {
                    Country = country,
                    Company = company
                });
        }

        public List<CountryDeveloperCount> GetCountriesWithDevelopersCount(int minDevelopers)
        {
            IQueryable<Country> query = _context.Country;
            IQueryable<CountryCompany> countryCompany = JoinCountryCompany(query, _context.company);
            IQueryable<CountryDeveloperPublisher> countryDeveloperPublisher = JoinDeveloperPublisher(countryCompany, _context.developerandpublisher);
            IQueryable<CountryDeveloperPublisher> res = _whereFunc.FilterCountryDeveloperPublisherByDeveloperPublisherType(countryDeveloperPublisher);
            IQueryable<IGrouping<Country, CountryDeveloperPublisher>> rrr = _groupbyFunc.GroupCountryDeveloperPublisherByCountry(res);
            IQueryable<CountryDeveloperCount> rr = _selectFunc.SelectCountryDeveloperCount(rrr);
            IQueryable<CountryDeveloperCount> r = _whereFunc.FilterCountryDeveloperCountByDeveloperCount(rr, minDevelopers);

            return r.ToList();
        }

        public List<PlayerGradeCount> GetGradeWithGameCountByPlayer(int player)
        {
            IQueryable<Grade> query = _context.grade;
            query = _whereFunc.FilterGradeByPlayer(query, player);

            var groupedQuery = _groupbyFunc.GroupGradeByGrade_Value(query);
            var r = _selectFunc.SelectPlayerGradeCount(groupedQuery);
            return r.OrderBy(data => data.Grade).ToList();
        }

        public List<PlatformInfoCount> GetPlatformWithGameCountByPlayer()
        {
            return _context.platform
                    .Join(_context.gameplatform,
                        platform => platform.ID,
                        gameplatform => gameplatform.Platform,
                        (platform, gameplatform) => new PlatformGamePlatform { Platform = platform, GamePlatform = gameplatform })
                    .GroupBy(data => new PlatformGroupKey { ID = data.Platform.ID, Device = data.Platform.Device, Emulator = data.Platform.Emulator, Version = data.Platform.Version })
                    .Select(group => new PlatformInfoCount
                    {
                        PlatformInfo = new Platform
                        {
                            ID = group.Key.ID,
                            Device = group.Key.Device,
                            Emulator = group.Key.Emulator,
                            Version = group.Key.Version
                        },
                        Count = group.Count()
                    })
                    .ToList();
        }

        public List<Game> GetTable_game()
        {
            return _context.Game.ToList();
        }

        public List<Shop> GetTable_shop()
        {
            return _context.Shop.ToList();
        }

        public List<Currency> GetTable_currency()
        {
            return _context.Currency.ToList();
        }

        public List<Language> GetTable_language()
        {
            return _context.language.ToList();
        }

        public List<YearGameCount> GetOneDecadeWithGameCount(int decade)
        {
            IQueryable<Game> query = _context.Game;
            query = _whereFunc.FilterListGameByDecade(query, decade);

            var groupedQuery = _groupbyFunc.GroupGameByYear(query);
            var result = _selectFunc.SelectYearandGameCount(groupedQuery);
            
            return result.ToList();
        }

        IEnumerable<IGrouping<int, GameWithYearandGrade>> SortGroupedGamesByKey(IEnumerable<IGrouping<int, GameWithYearandGrade>> query)
        {
            return query.OrderBy(group => group.Key);
        }


        public List<DecadeGameCount> GetDecadesWithGameCount()
        {
            IQueryable<Game> query = _context.Game;
            var result = _selectFunc.SelectGameWithYearandGrade(query);
            var gamesWithGrades = result.AsEnumerable().ToList();
            var groupedGames = _groupbyFunc.GroupListOfGameWithYearandGradeByYear(gamesWithGrades);
            var r = SortGroupedGamesByKey(groupedGames);
            var res = _selectFunc.SelectDecadeGameCount(r);
            return res.ToList();
        }

        public async Task<List<Achievement>> GetAchievementsById_GameandPlayer_Async(int id_game, int player)
        {
            IQueryable<Achievement> query = _context.Achievement;
            query = _whereFunc.FilterAchievementById_GameandPlayer(query, id_game, player);
            return await query.ToListAsync();
        }

        public async Task<List<AchievementPercentInShop>> GetAchievementsinshopById_GameandPlayer_Async(int id_game, int player)
        {
            IQueryable<AchievementPercentInShop> query = _context.achievementPercentInShop;
            query = _whereFunc.FilterAchievementinshopById_GameandPlayer(query, id_game, player);
            return await query.ToListAsync();
        }

        public async Task<List<AchievementPercentInGame>> GetAchievementsingameById_GameandPlayer_Async(int id_game, int player)
        {
            IQueryable<AchievementPercentInGame> query = _context.achievementPercentInGame;
            query = _whereFunc.FilterAchievementingameById_GameandPlayer(query, id_game, player);
            return await query.ToListAsync();
        }

        public async Task<List<AchievementHighDifficulty>> GetAchievementshighdifficultyById_GameandPlayer_Async(int id_game, int player)
        {
            IQueryable<AchievementHighDifficulty> query = _context.achievementHighDifficulty;
            query = _whereFunc.FilterAchievementshighdifficultyById_GameandPlayer(query, id_game, player);
            return await query.ToListAsync();
        }

        public async Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player)
        {
            IQueryable<DLC> query = _context.dlc;
            query = _whereFunc.FilterDLCById_GameandPlayer(query, id_game, player);
            return await query.ToListAsync();
        }

        public async Task<List<string>> GetDevelopersById_Game_Async(int id_game)
        {
            IQueryable<DeveloperAndPublisher> query = _context.developerandpublisher;
            IQueryable<DeveloperAndPublisher> r = _whereFunc.FilterDeveloperAndPublisherById_GameandType(query, id_game, 1);

            return await r
                .Join(
                    _context.company,
                    dp => dp.Id_Company,
                    c => c.ID,
                    (dp, c) => c.Name
                )
                .ToListAsync();
        }

        public async Task<List<string>> GetPublishersById_Game_Async(int id_game)
        {
            IQueryable<DeveloperAndPublisher> query = _context.developerandpublisher;
            IQueryable<DeveloperAndPublisher> r = _whereFunc.FilterDeveloperAndPublisherById_GameandType(query, id_game, 2);

            return await r
                .Join(
                    _context.company,
                    dp => dp.Id_Company,
                    c => c.ID,
                    (dp, c) => c.Name
                )
                .ToListAsync();
        }

        public async Task<List<string>> GetLanguagesById_Game_Async(int id_game)
        {
            IQueryable<GameLanguage> query = _context.gamelanguage;
            IQueryable<GameLanguage> r = _whereFunc.FilterGameLanguageByGame_ID(query, id_game);
            return await r
                .Join(
                    _context.language,
                    dp => dp.Language_Id,
                    c => c.ID,
                    (dp, c) => c.Name
                )
                .ToListAsync();
        }

        public Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId)
        {
            IQueryable<Game> query = _context.Game;
            IQueryable<GameGradeGotyDto> sel = _selectFunc.SelectGameGradeGotyDto(query, userId);
            IQueryable<GameGradeGotyDto> wh = _whereFunc.FilterGameGradeGotyDtoByTwoYear(sel);

            return wh
                .Select(g => new
                {
                    g.Name,
                    g.Year,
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
                })
                .GroupBy(g => g.Year)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Grade != ""
                        ? x.Grade + x.Name
                        : x.GotyStatus != null && x.GotyStatus != ""
                            ? x.GotyStatus + x.Name
                            : x.Name
                    ).ToArray()
                );
        }

        public string[] GetArrayGamesByYearWithGotySign(int userId, int choosed_year)
        {
            IQueryable<Game> query = _context.Game;
            IQueryable<GameGradeGotyDto> sel = _selectFunc.SelectGameGradeGotyDto(query, userId);
            IQueryable<GameGradeGotyDto> wh = _whereFunc.FilterGameGradeGotyDtoByOneYear(sel, choosed_year);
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
            return _context.Game
                .AsNoTracking()
                .Select(g => new CatalogModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    Serie = g.Serie,
                    Year = g.Year,
                    ImagePath = g.Id,

                    Count = _context.CountWalkthrough
                        .Where(cw => cw.Id_Game == g.Id)
                        .Select(cw => cw.Value)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        public async Task<List<CatalogModel2>> GetGamesWithDetailsAsync(int userId)
        {
            var query =
                from g in _context.Game

                join olg in _context.ownListGame
                    on g.Id equals olg.Id_Game into olgGroup
                from olg in olgGroup.DefaultIfEmpty()

                join o in _context.own
                    on olg.ID_Own equals o.Id into oGroup
                from o in oGroup.DefaultIfEmpty()

                join cw in _context.CountWalkthrough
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

                    Grade = _context.grade
                            .Where(q => q.Id_Game == grp.Key.Id && q.Player == userId)
                            .Select(q => q.Grade_Value)
                            .FirstOrDefault()
                };

            return await query.ToListAsync();
        }

        public List<CompanyDto> GetListOfCompanies()
        {
            IQueryable<Company> query = _context.company;
            IQueryable<CompanyDto> r = _selectFunc.SelectCompanyDto(query);

            return r.ToList();
        }

        public List<PlatformDto> GetListOfPlatforms()
        {
            IQueryable<Platform> query = _context.platform;
            IQueryable<PlatformDto> r = _selectFunc.SelectPlatformDto(query);

            return r.ToList();
        }

        public async Task<List<CatalogModel>> GetReplayGames_Async(int player)
        {
            IQueryable<Game> query = _context.Game;
            query = _whereFunc.FilterListGameByPlayerandOpenStatusForReplay(query, player);
            var res = _selectFunc.SelectCatalogModel(query);
            return await res.ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetCardsForChange_Async(int player)
        {
            var cards = await (from grade in _context.grade
                          join game in _context.Game on grade.Id_Game equals game.Id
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

            var groups = await (
                from crg in _context.CustomRatingGroup
                where crg.Player == player
                select new GroupWithGames
                {
                    GroupId = crg.ID,
                    Name = crg.Name,
                    Player = crg.Player,
                    Grade = crg.GradeOfGroup,
                    GameIds = _context.CustomRatingGroupListGame
                        .Where(x => x.CustomRatingGroupId == crg.ID)
                        .Select(x => x.GameId)
                        .ToList()
                }
            ).ToListAsync();

            var gameIdsInGroups = groups.SelectMany(g => g.GameIds).ToHashSet();

            cards = cards
                .Where(c => !gameIdsInGroups.Contains(c.Id_Game))
                .ToList();

            var gameNamesDict = await _context.Game
                .ToDictionaryAsync(g => g.Id, g => g.Name);

            foreach (var group in groups)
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

            var abb = _context.Abbreviation.ToList();

            foreach (var card in cards)
                foreach (var a in abb)
                    if (card.Name.Contains(a.Original.Trim()))
                    {
                        card.Name = card.Name.Replace(a.Original.Trim(), a.Value);
                        break;
                    }
                                 
            return cards;
        }

        public async Task<IEnumerable<Card>> GetCardsForChange_Async(int player, int grade_Value)
        {
            var cards = await (from grade in _context.grade
                          join game in _context.Game on grade.Id_Game equals game.Id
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
                from crg in _context.CustomRatingGroup
                where crg.Player == player && crg.GradeOfGroup == grade_Value
                select new GroupWithGames
                {
                    GroupId = crg.ID,
                    Name = crg.Name,
                    Player = crg.Player,
                    Grade = crg.GradeOfGroup,
                    GameIds = _context.CustomRatingGroupListGame
                        .Where(x => x.CustomRatingGroupId == crg.ID)
                        .Select(x => x.GameId)
                        .ToList()
                }
            ).ToListAsync();

            var gameIdsInGroups = groups.SelectMany(g => g.GameIds).ToHashSet();

            cards = cards
                .Where(c => !gameIdsInGroups.Contains(c.Id_Game))
                .ToList();

            var gameNamesDict = await _context.Game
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

            var abb = _context.Abbreviation.ToList();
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

        public List<IDictionary<string, object>> Ownership_ModelRet()
        {
            var query =
                from g in _context.Game

                join olg in _context.ownListGame
                    on g.Id equals olg.Id_Game into olgGroup
                from olg in olgGroup.DefaultIfEmpty()

                join o in _context.own.Where(o => o.Player == 2)
                    on olg.ID_Own equals o.Id into oGroup
                from o in oGroup.DefaultIfEmpty()

                group o by new
                {
                    g.Id,
                    g.Name
                }
                into grp

                select new
                {
                    grp.Key.Id,
                    grp.Key.Name,

                    Epic = grp.Any(o => o != null && o.Shop == 5),
                    Steam = grp.Any(o => o != null && o.Shop == 6),
                    Uplay = grp.Any(o => o != null && o.Shop == 7),
                    NintendoEShop = grp.Any(o => o != null && o.Shop == 11),
                    NintendoCartridge = grp.Any(o => o != null && (o.Shop == 13 || o.Shop == 1 || o.Shop == 2 || o.Shop == 3 || o.Shop == 4 || o.Shop == 21)),
                    Rockstar = grp.Any(o => o != null && o.Shop == 17),
                    EA = grp.Any(o => o != null && o.Shop == 18)
                };

            var data = query.ToList();

            return data.Select(x => (IDictionary<string, object>)new Dictionary<string, object>
            {
                { "GameId", x.Id },
                { "GameName", x.Name },
                { "Epic", x.Epic ? "+" : "-" },
                { "Steam", x.Steam ? "+" : "-" },
                { "Uplay", x.Uplay ? "+" : "-" },
                { "Nintendo Switch eShop", x.NintendoEShop ? "+" : "-" },
                { "Nintendo Switch cartridge", x.NintendoCartridge ? "+" : "-" },
                { "Rockstar Games Launcher", x.Rockstar ? "+" : "-" },
                { "EA app", x.EA ? "+" : "-" }
            }).ToList();
        }

        public List<IDictionary<string, object>> Game_ModelRetCropped()
        {
            return new List<IDictionary<string, object>>(_context.Game.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Value", e.Name }
            }).ToList());
        }

        public List<IDictionary<string, object>> Own_ModelRetCropped()
        {
            return new List<IDictionary<string, object>>(_context.own.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Value", e.Game + " in " + e.Shop + " (" + e.Player + ")" }
            }).ToList());
        }

        

        public List<WishList> GetTable_Wishlist_ByPlayer(int player)
        {
            IQueryable<WishList> query = _context.WishList;
            query = _whereFunc.FilterWishListByPlayer(query, player);

            return query.ToList();
        }
    }

    internal class GroupWithGames
    {
        public int GroupId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Player { get; set; }
        public int Grade { get; set; }
        public required List<int> GameIds { get; set; }
    }

    public class CountryCompany
    {
        public Country Country { get; set; }
        public Company Company { get; set; }
    }
}