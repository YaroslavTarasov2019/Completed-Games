using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Queries;

public interface ISelect_func
{
    IQueryable<YearGameCount> SelectYearandGameCount(IQueryable<IGrouping<int, Game>> query);
    IQueryable<GameWithYearandGrade> SelectGameWithYearandGrade(IQueryable<Game> query);
    IEnumerable<DecadeGameCount> SelectDecadeGameCount(IEnumerable<IGrouping<int, GameWithYearandGrade>> query);
    IQueryable<CatalogModel> SelectCatalogModel(IQueryable<Game> query);
    IQueryable<PlayerGradeCount> SelectPlayerGradeCount(IQueryable<IGrouping<int, Grade>> query);
    IQueryable<CountryDeveloperCount> SelectCountryDeveloperCount(IQueryable<IGrouping<Country, CountryDeveloperPublisher>> query);
    IQueryable<CompanyDto> SelectCompanyDto(IQueryable<Company> query);
    IQueryable<PlatformDto> SelectPlatformDto(IQueryable<Platform> query);
    IQueryable<ShopDto> SelectShopDto(IQueryable<Shop> query);
    IQueryable<GameGradeGotyDto> SelectGameGradeGotyDto(IQueryable<Game> query, int userId);
    IQueryable<PlatformInfoCount> SelectPlatformInfoCount(IQueryable<IGrouping<PlatformGroupKey, PlatformGamePlatform>> query);
    IEnumerable<GameShopInfo> SelectGameShopInfo(IQueryable<IGrouping<Id_and_Name, GameOwnData>> query);
}
