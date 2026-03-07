using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteServer.Contexts;
using SiteServer.DataBaseModel;
using SiteServer.Interfaces.Repository;
using SiteServer.Model;

namespace SiteServer.Repository
{
    public class Get_List_Repository : IGet_List_Repository
    {
        private readonly DBContext _context;

        public Get_List_Repository(DBContext context)
        {
            _context = context;
        }

        public List<CountryPublisherCount> GetCountriesWithPublishersCount(int minPublishers)
        {
            return (from country in _context.country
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

        public List<CountryDeveloperCount> GetCountriesWithDevelopersCount(int minDevelopers)
        {
            return (from country in _context.country
                    join company in _context.company
                                                   on country.ID equals company.Country
                    join developerPublisher in _context.developerandpublisher
                        on company.ID equals developerPublisher.Id_Company
                    where developerPublisher.Type == 2
                    group developerPublisher by country into groupedData
                    select new CountryDeveloperCount
                    {
                        Country = groupedData.Key,
                        DeveloperCount = groupedData.Count()
                    })
                    .Where(c => c.DeveloperCount >= minDevelopers)
                    .ToList();
        }

        public List<PlayerGradeCount> GetGradeWithGameCountByPlayer(int player)
        {
            return _context.grade
                    .Where(g => g.Player == player)
                    .GroupBy(game => game.Grade_Value)
                    .Select(group => new PlayerGradeCount
                    {
                        Grade = group.Key,
                        GameCount = group.Count()
                    })
                    .OrderBy(data => data.Grade)
                    .ToList();
        }

        public List<PlatformInfoCount> GetPlatformWithGameCountByPlayer()
        {
            return _context.platform
                    .Join(_context.gameplatform,
                        platform => platform.ID,
                        gameplatform => gameplatform.Platform,
                        (platform, gameplatform) => new { Platform = platform, GamePlatform = gameplatform })
                    .GroupBy(data => new { data.Platform.ID, data.Platform.Device, data.Platform.Emulator, data.Platform.Version })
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

        public List<ListGame> GetTable_listgame()
        {
            return _context.listgame.ToList();
        }

        public List<Language> GetTable_language()
        {
            return _context.language.ToList(); ;
        }

        public List<YearGameCount> GetOneDecadeWithGameCount(int decade)
        {
            return _context.listgame
                .Where(game => decade - 9 <= game.Year && game.Year <= decade)
                .GroupBy(game => game.Year)
                .Select(group => new YearGameCount
                {
                    Year = group.Key.ToString(),
                    GameCount = group.Count()
                })
                .ToList();
        }

        public List<DecadeGameCount> GetDecadesWithGameCount()
        {   
            // сначала получаем список игр с их FirstGrade в памяти
            var gamesWithGrades = _context.listgame
                .Select(game => new
                {
                    game.Name,
                    game.Year,
                    FirstGrade = _context.grade
                        .Where(g => g.Id_Game == game.Id && g.Player == 4)
                        .OrderByDescending(g => g.Id)
                        .FirstOrDefault()
                })
                .AsEnumerable() // <-- здесь материализуем в память, чтобы следующий Count выполнялся в C#
                .ToList();

            // теперь группируем и считаем в памяти
            var result = gamesWithGrades
                .GroupBy(game => game.Year)
                .OrderBy(group => group.Key)
                .Select(group => new DecadeGameCount
                {
                    Decade = group.Key.ToString(),
                    GameCount = group.Count(),
                    GameCount2 = group.Count(l => l.FirstGrade != null && l.FirstGrade.Grade_Value > 0)
                })
                .ToList();

            return result;
        }

        public async Task<List<Achievement>> GetAchievementsById_GameandPlayer_Async(int id_game, int player)
        {
            return await _context.achievement.Where(x => x.Id_Game == id_game && x.Player == player).ToListAsync();
        }

        public async Task<List<DLC>> GetDLCById_GameandPlayer_Async(int id_game, int player)
        {
            return await _context.dlc.Where(x => x.Id_Game == id_game && x.Player == player).ToListAsync();
        }

        public async Task<List<string>> GetDevelopersById_Game_Async(int id_game)
        {
            return await (from dp in _context.developerandpublisher
                          join c in _context.company on dp.Id_Company equals c.ID
                          where dp.Id_Game == id_game && dp.Type == 1
                          select c.Name).ToListAsync();
        }

        public async Task<List<string>> GetPublishersById_Game_Async(int id_game)
        {
            return await (from dp in _context.developerandpublisher
                          join c in _context.company on dp.Id_Company equals c.ID
                          where dp.Id_Game == id_game && dp.Type == 2
                          select c.Name).ToListAsync();
        }

        public async Task<List<string>> GetLanguagesById_Game_Async(int id_game)
        {
            return await (from dp in _context.gamelanguage
                          join c in _context.language on dp.Language_Id equals c.ID
                          where dp.Game_ID == id_game
                          select c.Name).ToListAsync();
        }

        public Dictionary<int, string[]> GetDictionaryGamesGroupedByYearWithGotySign(int userId)
        {
            return _context.listgame
                            .Select(game => new
                            {
                                game.Name,
                                game.Year,
                                FirstGrade = _context.grade
                                    .Where(g => g.Id_Game == game.Id && g.Player == userId)
                                    .OrderByDescending(g => g.Id)
                                    .FirstOrDefault(),
                                Goty = _context.gameOfTheYear
                                    .Where(g => g.Id_Game == game.Id && g.Player == userId)
                                    .OrderByDescending(g => g.Id)
                                    .FirstOrDefault()
                            })
                            .Where(g => g.Year >= 1980 && g.Year <= 2030)
                            .Select(g => new
                            {
                                g.Name,
                                g.Year,
                                Grade = g.FirstGrade != null && g.FirstGrade.Grade_Value != 0 ? "" : "*B*Y*",
                                Player = g.Goty != null ? g.Goty.Player : (int?)null,
                                GotyStatus = g.Goty != null
                                    ? g.Goty.Status == 8
                                        ? "*G*Y*"
                                        : g.Goty.Status == 9
                                            ? "*Y*Y*"
                                            : g.Goty.Status == 10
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
            return _context.listgame
                    .Select(game => new
                    {
                        game.Name,
                        game.Year,
                        FirstGrade = _context.grade
                            .Where(g => g.Id_Game == game.Id && g.Player == userId)
                            .OrderByDescending(g => g.Id)
                            .FirstOrDefault(),
                        Goty = _context.gameOfTheYear
                            .Where(g => g.Id_Game == game.Id && g.Player == userId)
                            .OrderByDescending(g => g.Id)
                            .FirstOrDefault()
                    })
                    .Where(g => g.Year == choosed_year)
                    .Select(g => new
                    {
                        g.Name,
                        GradePrefix = g.FirstGrade != null && g.FirstGrade.Grade_Value != 0 ? "" : "*B*Y*",
                        GotyPrefix = g.Goty != null
                            ? g.Goty.Status == 8
                                ? "*G*Y*"
                                : g.Goty.Status == 9
                                    ? "*Y*Y*"
                                    : g.Goty.Status == 10
                                        ? "*R*Y*"
                                        : ""
                            : ""
                    })
                    .Select(g =>
                        (g.GradePrefix != "" ? g.GradePrefix : g.GotyPrefix) + g.Name
                    )
                    .ToArray();
        }

        public async Task<List<CatalogModel>> GetGamesWithDetailsAsync()
        {
            /*        var listgame1 = _context.listgame.ToList();


                    var listgameIds = listgame1.Select(lg => lg.Id).ToList();

                    var ownlistgame = _context.ownListGame.Where(p => listgameIds.Contains(p.Id_Game)).ToList();

                    var ownlistgameIds = ownlistgame.Select(lg => lg.ID_Own).ToList();

                    var own = _context.own.Where(p => ownlistgameIds.Contains(p.Id)).ToList();

                    var result = new List<IDictionary<string, object>>();

                    foreach (var g in listgame1)
                    {
                        var forgame = ownlistgame.Where(o => o.Id_Game == g.Id).ToList();

                        if (forgame.Count == 0)
                        {
                            result.Add(new Dictionary<string, object>
                            {
                                { "GameId", g.Id },
                                { "GameName", g.Name },
                                { "Epic", "-" },
                                { "Steam", "-" },
                                { "Uplay", "-" }
                            });
                            continue;
                        }

                        bool e = false;
                        bool s = false;
                        bool u = false;

                        foreach (var fg in forgame)
                        {
                            var ownforone = own.FirstOrDefault(o => o.Id == fg.ID_Own);
                            if (ownforone == null)
                                continue;
                            if (ownforone.Shop == 5)
                                e = true;
                            if (ownforone.Shop == 6)
                                s = true;
                            if (ownforone.Shop == 7)
                                u = true;
                        }
                        result.Add(new Dictionary<string, object>
                        {
                            { "GameId", g.Id },
                            { "GameName", g.Name },
                            { "Epic", e ? "+" : "-" },
                            { "Steam", s ? "+" : "-" },
                            { "Uplay", u ? "+" : "-" }
                        });
                    }
            */

            /*
                        var a = await (
                            from listgame in _context.listgame
                            join details in _context.countWalkthrough on listgame.Id equals details.Id_Game
                            select new CatalogModel
                            {
                                Id = listgame.Id,
                                Name = listgame.Name,
                                ImagePath = listgame.Id,
                                Serie = listgame.Serie,
                                Year = listgame.Year,
                                Count = details.Value,
                                GradeY = _context.grade
                                             .Where(g => g.Id_Game == listgame.Id && g.Player == 4)
                                             .Select(g => g.Grade_Value)
                                             .FirstOrDefault(),
                                GradeD = _context.grade
                                             .Where(g => g.Id_Game == listgame.Id && g.Player == 3)
                                             .Select(g => g.Grade_Value)
                                             .FirstOrDefault()
                            }
                        ).ToListAsync();

                        */

            var query =
    from g in _context.listgame

        // LEFT JOIN ownListGame
    join olg in _context.ownListGame
        on g.Id equals olg.Id_Game into olgGroup
    from olg in olgGroup.DefaultIfEmpty()

        // LEFT JOIN own
    join o in _context.own
        on olg.ID_Own equals o.Id into oGroup
    from o in oGroup.DefaultIfEmpty()

        // JOIN countWalkthrough
    join cw in _context.countWalkthrough
        on g.Id equals cw.Id_Game

    group new { o, cw } by new
    {
        g.Id,
        g.Name,
        g.Serie,
        g.Year
    }
    into grp

    select new CatalogModel
    {
        Id = grp.Key.Id,
        Name = grp.Key.Name,
        Serie = grp.Key.Serie,
        Year = grp.Key.Year,
        ImagePath = grp.Key.Id,
        Count = grp.Where(x => x.cw.Id_Game == grp.Key.Id).Select(x => x.cw.Value).FirstOrDefault(),

        EpicY = grp.Any(x => x.o != null && x.o.Shop == 5 && x.o.Player == 4) ? "+" : "-",
        SteamY = grp.Any(x => x.o != null && x.o.Shop == 6 && x.o.Player == 4) ? "+" : "-",
        UplayY = grp.Any(x => x.o != null && x.o.Shop == 7 && x.o.Player == 4) ? "+" : "-",
        EpicD = grp.Any(x => x.o != null && x.o.Shop == 5 && x.o.Player == 3) ? "+" : "-",
        SteamD = grp.Any(x => x.o != null && x.o.Shop == 6 && x.o.Player == 3) ? "+" : "-",
        UplayD = grp.Any(x => x.o != null && x.o.Shop == 7 && x.o.Player == 3) ? "+" : "-",

        GradeY = _context.grade
                 .Where(q => q.Id_Game == grp.Key.Id && q.Player == 4)
                 .Select(q => q.Grade_Value)
                 .FirstOrDefault(),

        GradeD = _context.grade
                 .Where(q => q.Id_Game == grp.Key.Id && q.Player == 3)
                 .Select(q => q.Grade_Value)
                 .FirstOrDefault()
    };

            var result = await query.ToListAsync();

            return result;
        }

        public List<CompanyDto> GetListOfCompanies()
        {
            return _context.company.Select(c => new CompanyDto { id = c.ID, name = c.Name }).ToList();
        }

        public List<PlatformDto> GetListOfPlatforms()
        {
            return _context.platform.Select(c => new PlatformDto { id = c.ID, device = c.Device, emulator = c.Emulator, version = c.Version }).ToList();
        }

        public List<ImageFile> GetListOfImageFile_StartWithValue_NameFile(int value)
        {
            string prefix = value.ToString() + "p";
            return _context.imageFile.Where(e => e.NameFile.StartsWith(prefix)).ToList();
        }

        public async Task<List<CatalogModel>> GetReplayGames_Async(int player)
        {
            return await (from listgame in _context.listgame
                          join details in _context.countWalkthrough on listgame.Id equals details.Id_Game
                          join details2 in _context.grade on listgame.Id equals details2.Id_Game
                          join details3 in _context.wannaReplayGame on listgame.Id equals details3.Id_Game
                          where details2.Player == player && details2.Grade_Value > 0
                          && details3.Status == "OPEN" && details3.Player == player
                          select new CatalogModel
                          {
                              Id = listgame.Id,
                              Name = listgame.Name,
                              ImagePath = listgame.Id,
                              Serie = listgame.Serie,
                              Year = listgame.Year,
                              Count = details.Value
                          }).ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetCardsForChange_Async(int player)
        {
            var cards = await (from grade in _context.grade
                          join game in _context.listgame on grade.Id_Game equals game.Id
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
                from crg in _context.customRatingGroup
                where crg.Player == player
                select new GroupWithGames
                {
                    GroupId = crg.ID,
                    Name = crg.Name,
                    Player = crg.Player,
                    Grade = crg.GradeOfGroup,
                    GameIds = _context.customRatingGroupListGame
                        .Where(x => x.CustomRatingGroupId == crg.ID)
                        .Select(x => x.GameId)
                        .ToList()
                }
            ).ToListAsync();

            var gameIdsInGroups = groups.SelectMany(g => g.GameIds).ToHashSet();

            cards = cards
                .Where(c => !gameIdsInGroups.Contains(c.Id_Game))
                .ToList();


            // 1. Получаем словарь всех игр
            var gameNamesDict = await _context.listgame
                .ToDictionaryAsync(g => g.Id, g => g.Name);

            foreach (var group in groups)
            {
                cards.Add(new Card
                {
                    Id = -group.GroupId,       // уникальный id (например, отрицательный)
                    Id_Game = -group.GroupId,  // чтобы не пересекалось с обычными Id_Game
                    Player = group.Player,
                    Line = group.Grade,        // оценка группы
                    Name = $"Группа: {group.Name}",
                    // Fullname = название всех игр группы
                    Fullname = string.Join(", ",
                        group.GameIds.Select(id =>
                            gameNamesDict.TryGetValue(id, out var gameName)
                                ? gameName
                                : $"#{id}"
                        )
                    )
                });
            }

            var abb = _context.abbreviation.ToList();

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

        public List<IDictionary<string, object>> ListGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.listgame.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Name", e.Name },
                { "Serie", e.Serie },
                { "Year", e.Year }
            }).ToList());
        }

        public List<IDictionary<string, object>> Country_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.country.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.ID },
                { "Name", e.Name }
            }).ToList());
        }

        public List<IDictionary<string, object>> DeveloperAndPublisher_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.developerandpublisher.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Id_Game },
                { "Type", e.Type },
                { "Id_Company", e.Id_Company }
            }).ToList());
        }

        public List<IDictionary<string, object>> DLC_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.dlc.Select((e) => new Dictionary<string, object>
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
            return new List<IDictionary<string, object>>(_context.gameplatform.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Id_Game },
                { "Platform", e.Platform }
            }).ToList());
        }

        public List<IDictionary<string, object>> Own_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.own.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Game", e.Game },
                { "Shop", e.Shop },
                { "Price", e.Price },
                { "Date", e.Date },
                { "Player", e.Player },
                { "Currency", e.Currency }
            }).ToList());
        }

        public List<IDictionary<string, object>> OwnListGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.ownListGame.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Id_Game", e.Id_Game },
                { "Type", e.Type },
                { "ID_Own", e.ID_Own }
            }).ToList());
        }

        public List<IDictionary<string, object>> Platform_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.platform.Select((e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Device },
                { "Emulator", e.Emulator },
                { "Version", e.Version }
            }).ToList());

        }

        public List<IDictionary<string, object>> Setting_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.setting.Select((e) => new Dictionary<string, object>
            {
                { "Id", e.Id },
                { "Property", e.Property },
                { "Value", e.Value }
            }).ToList());

        }

        public List<IDictionary<string, object>> Comment_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.comment.Select((e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Text", e.Text },
                { "Date", e.Date }
            }).ToList());

        }

        public List<IDictionary<string, object>> Language_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.language.Select((e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Name }
            }).ToList());

        }


        public List<IDictionary<string, object>> Company_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.company.Select((e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Name", e.Name },
                { "Country", e.Country }
            }).ToList());

        }

        public List<IDictionary<string, object>> GameLanguage_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.gamelanguage.Select((e) => new Dictionary<string, object>
            {
                { "ID", e.ID },
                { "Game_ID", e.Game_ID },
                { "Language_Id", e.Language_Id }
            }).ToList());

        }

        public List<IDictionary<string, object>> Grade_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.grade.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Grade_Value", e.Grade_Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CountWalktrough_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.countWalkthrough.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Serie_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.serie.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> ImportantWord_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.importantWord.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Word", e.Word }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Achievement_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.achievement.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Text", e.Text }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Abbreviation_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.abbreviation.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Original", e.Original },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Wishlist_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.wishList.Select((e) => new Dictionary<string, object>
                        {
                            { "Id", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Status", e.Status }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CustomGroup_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.customGroup.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Name", e.Name },
                            { "Player", e.Player }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CustomGroupListGameTierList_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.customGroupListGameTierList.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "GameId", e.GameId },
                            { "CustomGroupId", e.CustomGroupId },
                            { "GradeInGroup", e.GradeInGroup }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CustomRatingGroup_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.customRatingGroup.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Name", e.Name },
                            { "Player", e.Player },
                            { "GradeOfGroup", e.GradeOfGroup }
                        }).ToList());

        }

        public List<IDictionary<string, object>> CustomRatingGroupListGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.customRatingGroupListGame.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "GameId", e.GameId },
                            { "CustomRatingGroupId", e.CustomRatingGroupId }
                        }).ToList());

        }

        public List<IDictionary<string, object>> GameOfTheYear_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.gameOfTheYear.Select((e) => new Dictionary<string, object>
                        {
                            { "Id", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Status", e.Status }
                        }).ToList());

        }

        public List<IDictionary<string, object>> GameTag_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.gameTag.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Id_Game", e.Id_Game },
                            { "Id_Tag", e.Id_Tag }
                        }).ToList());

        }

        public List<IDictionary<string, object>> ImageFile_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.imageFile.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "NameFile", e.NameFile }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Note_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.note.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Id_Game", e.Id_Game },
                            { "Value", e.Value }
                        }).ToList());

        }

        public List<IDictionary<string, object>> ReleaseDate_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.releaseDate.Select((e) => new Dictionary<string, object>
                        {
                            { "ID", e.ID },
                            { "Id_Game", e.Id_Game },
                            { "Platform_Name", e.Platform_Name },
                            { "Day", e.Day },
                            { "Month", e.Month },
                            { "Year", e.Year }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Tag_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.tag.Select((e) => new Dictionary<string, object>
                        {
                            { "Name", e.Name },
                            { "ID", e.ID }
                        }).ToList());

        }

        public List<IDictionary<string, object>> WannaReplayGame_ModelRet()
        {
            return new List<IDictionary<string, object>>(_context.wannaReplayGame.Select((e) => new Dictionary<string, object>
                        {
                            { "Id", e.Id },
                            { "Id_Game", e.Id_Game },
                            { "Player", e.Player },
                            { "Status", e.Status }
                        }).ToList());

        }

        public List<IDictionary<string, object>> Ownership_ModelRet()
        {
            var listgame = _context.listgame.ToList();

            var listgameIds = listgame.Select(lg => lg.Id).ToList();

            var ownlistgame = _context.ownListGame.Where(p => listgameIds.Contains(p.Id_Game)).ToList();

            var ownlistgameIds = ownlistgame.Select(lg => lg.ID_Own).ToList();

            var own = _context.own.Where(p => p.Player == 4 && ownlistgameIds.Contains(p.Id)).ToList();

            var result = new List<IDictionary<string, object>>();

            foreach (var g in listgame)
            {
                var forgame = ownlistgame.Where(o => o.Id_Game == g.Id).ToList();

                if (forgame.Count == 0)
                {
                    result.Add(new Dictionary<string, object>
                    {
                        { "GameId", g.Id },
                        { "GameName", g.Name },
                        { "Epic", "-" },
                        { "Steam", "-" },
                        { "Uplay", "-" },
                        { "Nintendo Switch eShop", "-" },
                        { "Nintendo Switch cartridge", "-" },
                        { "Rockstar Games Launcher", "-" },
                        { "EA app", "-" }
                    });
                    continue;
                }

                bool e = false;
                bool s = false;
                bool u = false;
                bool eN = false;
                bool cN = false;
                bool r = false;
                bool ea = false;

                foreach (var fg in forgame)
                {
                    var ownforone = own.FirstOrDefault(o => o.Id == fg.ID_Own);
                    if (ownforone == null)
                        continue;
                    if (ownforone.Shop == 5)
                        e = true;
                    if (ownforone.Shop == 6)
                        s = true;
                    if (ownforone.Shop == 7)
                        u = true;
                    if (ownforone.Shop == 11)
                        eN = true;
                    if (ownforone.Shop == 13)
                        cN = true;
                    if (ownforone.Shop == 17)
                        r = true;
                    if (ownforone.Shop == 18)
                        ea = true;
                }
                result.Add(new Dictionary<string, object>
                {
                    { "GameId", g.Id },
                    { "GameName", g.Name },
                    { "Epic", e ? "+" : "-" },
                    { "Steam", s ? "+" : "-" },
                    { "Uplay", u ? "+" : "-" },
                    { "Nintendo Switch eShop", eN ? "+" : "-" },
                    { "Nintendo Switch cartridge", cN ? "+" : "-" },
                    { "Rockstar Games Launcher", r ? "+" : "-" },
                    { "EA app", ea ? "+" : "-" }
                });
            }

            return result;
        }

        public List<IDictionary<string, object>> ListGame_ModelRetCropped()
        {
            return new List<IDictionary<string, object>>(_context.listgame.Select((e) => new Dictionary<string, object>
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
            return _context.wishList.Where(e => e.Player == player).ToList();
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

    class OwnershipRecord
    {
        public int GameId { get; set; }
        public string GameName { get; set; } = string.Empty;
        public string Epic { get; set; } = string.Empty;
        public string Steam { get; set; } = string.Empty;
        public string Uplay { get; set; } = string.Empty;
    }
}