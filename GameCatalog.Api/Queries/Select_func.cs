using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Queries;

public class Select_func(DBContext context) : ISelect_func
{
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
            FirstGrade = context.Grade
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
            GameCount2 = group.Count(l => l.FirstGrade?.Grade_Value > 0)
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

            Count = context.CountWalkthrough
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

    public IQueryable<ShopDto> SelectShopDto(IQueryable<Shop> query)
    {
        return query.Select(c => new ShopDto
        {
            id = c.Id,
            name = c.Name
        });
    }

    public IQueryable<GameGradeGotyDto> SelectGameGradeGotyDto(IQueryable<Game> query, int userId)
    {
        return query.Select(game => new GameGradeGotyDto
        {
            Name = game.Name,
            Year = game.Year,
            FirstGrade = context.Grade
                .Where(g => g.Id_Game == game.Id && g.Player == userId)
                .OrderByDescending(g => g.Id)
                .FirstOrDefault(),
            Goty = context.GameOfTheYear
                .Where(g => g.Id_Game == game.Id && g.Player == userId)
                .OrderByDescending(g => g.Id)
                .FirstOrDefault()
        });
    }

    public IQueryable<PlatformInfoCount> SelectPlatformInfoCount(IQueryable<IGrouping<PlatformGroupKey, PlatformGamePlatform>> query)
    {
        return query.Select(group => new PlatformInfoCount
                {
                    PlatformInfo = new Platform
                    {
                        ID = group.Key.ID,
                        Device = group.Key.Device,
                        Emulator = group.Key.Emulator,
                        Version = group.Key.Version
                    },
                    Count = group.Count()
                });
    }

    public IEnumerable<GameShopInfo> SelectGameShopInfo(IQueryable<IGrouping<Id_and_Name, GameOwnData>> query)
    {
        return query.Select(grp => new GameShopInfo
            {
                GameId = grp.Key.Id,
                GameName = grp.Key.Name,

                Epic = grp.Any(x => x.Own != null && x.Own.Shop == 5)
                    ? "+"
                    : "-",

                Steam = grp.Any(x => x.Own != null && x.Own.Shop == 6)
                    ? "+"
                    : "-",

                Uplay = grp.Any(x => x.Own != null && x.Own.Shop == 7)
                    ? "+"
                    : "-",

                NintendoSwitchEShop =
                    grp.Any(x => x.Own != null && x.Own.Shop == 11)
                        ? "+"
                        : "-",

                NintendoSwitchCartridge =
                    grp.Any(x =>
                        x.Own != null &&
                        (
                            x.Own.Shop == 13 ||
                            x.Own.Shop == 1 ||
                            x.Own.Shop == 2 ||
                            x.Own.Shop == 3 ||
                            x.Own.Shop == 4 ||
                            x.Own.Shop == 21 ||
                            x.Own.Shop == 8
                        ))
                        ? "+"
                        : "-",

                RockstarGamesLauncher =
                    grp.Any(x => x.Own != null && x.Own.Shop == 17)
                        ? "+"
                        : "-",

                EAApp =
                    grp.Any(x => x.Own != null && x.Own.Shop == 18)
                        ? "+"
                        : "-"
            });
    }


}
