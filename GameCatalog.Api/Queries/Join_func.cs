using System.Numerics;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Queries
{
    public class Join_func: IJoin_func
    {
        private readonly DBContext _context;

        public Join_func(DBContext context)
        {
            _context = context;
        }

        public IQueryable<string> JoinCompanyName(IQueryable<DeveloperAndPublisher> query)
        {
            return query.Join(
                    _context.Company,
                    dp => dp.Id_Company,
                    c => c.ID,
                    (dp, c) => c.Name
                );
        }

        public IQueryable<CountryDeveloperPublisher> JoinDeveloperPublisher(IQueryable<CountryCompany> query, IQueryable<DeveloperAndPublisher> developerPublishers)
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

        public IQueryable<CountryCompany> JoinCountryCompany(IQueryable<Country> countries, IQueryable<Company> companies)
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
    }
}
