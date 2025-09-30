using Microsoft.EntityFrameworkCore;
using SiteServer.Contexts;
using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Repository.Get_List_Repository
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
                    .GroupBy(game => (int)game.Grade_Value)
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
                    .GroupBy(data => new { data.Platform.ID, data.Platform.Name, data.Platform.Emulator, data.Platform.Version })
                    .Select(group => new PlatformInfoCount
                    {
                        PlatformInfo = new Platform
                        {
                            ID = group.Key.ID,
                            Name = group.Key.Name,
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
            return _context.listgame
                    .GroupBy(game => game.Year)
                    .OrderBy(group => group.Key)
                    .Select(group => new DecadeGameCount
                    {
                        Decade = group.Key.ToString(),
                        GameCount = group.Count()
                    })
                    .ToList();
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
            return await (from listgame in _context.listgame
                          join details in _context.countWalkthrough on listgame.Id equals details.Id_Game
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

        public List<CompanyDto> GetListOfCompanies()
        {
            return _context.company.Select(c => new CompanyDto { id = c.ID, name = c.Name }).ToList();
        }

        public async Task<List<CatalogModel>> GetReplayGames_Async(int player)
        {
            // Нужно доделвть вібор игрока

            return await (from listgame in _context.listgame
                          join details in _context.countWalkthrough on listgame.Id equals details.Id_Game
                          join details2 in _context.grade on listgame.Id equals details2.Id_Game
                          join details3 in _context.wannaReplayGame on listgame.Id equals details3.Id_Game
                          where (details2.Player == 3 && details2.Grade_Value > 0
                          && details3.Status == "OPEN" && details3.Player == 3)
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
    }
}
