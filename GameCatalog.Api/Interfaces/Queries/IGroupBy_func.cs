using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Interfaces.Queries
{
    public interface IGroupBy_func
    {
        IQueryable<IGrouping<int, Grade>> GroupGradeByGrade_Value(IQueryable<Grade> query);
        IQueryable<IGrouping<int, Game>> GroupGameByYear(IQueryable<Game> query);
        IEnumerable<IGrouping<int, GameWithYearandGrade>> GroupListOfGameWithYearandGradeByYear(List<GameWithYearandGrade> query);

        IQueryable<IGrouping<Country, CountryDeveloperPublisher>> GroupCountryDeveloperPublisherByCountry(IQueryable<CountryDeveloperPublisher> query);
    }
}
