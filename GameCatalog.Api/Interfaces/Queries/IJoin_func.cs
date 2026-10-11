using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Interfaces.Queries;

public interface IJoin_func
{
    IQueryable<string> JoinCompanyName(IQueryable<DeveloperAndPublisher> query);

    IQueryable<CountryDeveloperPublisher> JoinDeveloperPublisher(IQueryable<CountryCompany> query, IQueryable<DeveloperAndPublisher> developerPublishers);

    IQueryable<CountryCompany> JoinCountryCompany(IQueryable<Country> countries, IQueryable<Company> companies);
}
