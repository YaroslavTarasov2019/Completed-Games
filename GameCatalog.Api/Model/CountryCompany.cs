using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model;

public class CountryCompany
{
    public Country Country { get; set; }
    public Company Company { get; set; }
}
