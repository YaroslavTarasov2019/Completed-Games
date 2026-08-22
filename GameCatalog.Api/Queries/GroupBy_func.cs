using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Queries;
using System.Numerics;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Queries
{
    public class GroupBy_func: IGroupBy_func
    {
        private readonly DBContext _context;

        public GroupBy_func(DBContext context)
        {
            _context = context;
        }

        public IQueryable<IGrouping<int, Grade>> GroupGradeByGrade_Value(IQueryable<Grade> query)
        {
            return query.GroupBy(x => x.Grade_Value);
        }

        public IQueryable<IGrouping<int, Game>> GroupGameByYear(IQueryable<Game> query)
        {
            return query.GroupBy(x => x.Year);
        }

        public IEnumerable<IGrouping<int, GameWithYearandGrade>> GroupListOfGameWithYearandGradeByYear(List<GameWithYearandGrade> query)
        {
            return query.GroupBy(x => x.Year);
        }

        public IQueryable<IGrouping<Country, CountryDeveloperPublisher>> GroupCountryDeveloperPublisherByCountry(IQueryable<CountryDeveloperPublisher> query)
        {
            return query.GroupBy(x => x.Country);
        }


    }
}
