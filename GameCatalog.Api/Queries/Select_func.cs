using System.Numerics;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Queries
{
    public class Select_func: ISelect_func
    {
        private readonly DBContext _context;

        public Select_func(DBContext context)
        {
            _context = context;
        }

        public IQueryable<YearGameCount> SelectYearandGameCount(IQueryable<IGrouping<int, Game>> query)
        {
            return query.Select(group => new YearGameCount
            {
                Year = group.Key.ToString(),
                GameCount = group.Count()
            });
        }

        public IQueryable<GameWithYearandGrade> SelectGameWithYearandGrade(IQueryable<Game> query)
        {
            return query.Select(game => new GameWithYearandGrade
            {
                Name = game.Name,
                Year = game.Year,
                FirstGrade = _context.grade
                    .Where(g => g.Id_Game == game.Id && g.Player == 2)
                    .OrderByDescending(g => g.Id)
                    .FirstOrDefault()
            });
        }

        public IEnumerable<DecadeGameCount> SelectDecadeGameCount(IEnumerable<IGrouping<int, GameWithYearandGrade>> query)
        {
            return query.Select(group => new DecadeGameCount
            {
                Decade = group.Key.ToString(),
                GameCount = group.Count(),
                GameCount2 = group.Count(l => l.FirstGrade != null && l.FirstGrade.Grade_Value > 0)
            });
        }

        public IQueryable<CatalogModel> SelectCatalogModel(IQueryable<Game> query)
        {
            return query.Select(g => new CatalogModel
            {
                Id = g.Id,
                Name = g.Name,
                ImagePath = g.Id,
                Serie = g.Serie,
                Year = g.Year,

                Count = _context.CountWalkthrough
                    .Where(c => c.Id_Game == g.Id)
                    .Select(c => c.Value)
                    .FirstOrDefault()
            });
        }

        public IQueryable<PlayerGradeCount> SelectPlayerGradeCount(IQueryable<IGrouping<int, Grade>> query)
        {
            return query.Select(group => new PlayerGradeCount
            {
                Grade = group.Key,
                GameCount = group.Count()
            });
        }

        public IQueryable<CountryDeveloperCount> SelectCountryDeveloperCount(IQueryable<IGrouping<Country, CountryDeveloperPublisher>> query)
        {
            return query.Select(groupedData => new CountryDeveloperCount
                {
                    Country = groupedData.Key,
                    DeveloperCount = groupedData.Count()
                });
        }

        public IQueryable<CompanyDto> SelectCompanyDto(IQueryable<Company> query)
        {
            return query.Select(c => new CompanyDto
            {
                id = c.ID,
                name = c.Name
            });
        }

        public IQueryable<PlatformDto> SelectPlatformDto(IQueryable<Platform> query)
        {
            return query.Select(c => new PlatformDto
            {
                id = c.ID,
                device = c.Device,
                emulator = c.Emulator,
                version = c.Version
            });
        }

        public IQueryable<GameGradeGotyDto> SelectGameGradeGotyDto(IQueryable<Game> query, int userId)
        {
            return query.Select(game => new GameGradeGotyDto
            {
                Name = game.Name,
                Year = game.Year,
                FirstGrade = _context.grade
                    .Where(g => g.Id_Game == game.Id && g.Player == userId)
                    .OrderByDescending(g => g.Id)
                    .FirstOrDefault(),
                Goty = _context.GameOfTheYear
                    .Where(g => g.Id_Game == game.Id && g.Player == userId)
                    .OrderByDescending(g => g.Id)
                    .FirstOrDefault()
            });
        }




    }
}
