using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class CountryDeveloperPublisher
    {
        public Country Country { get; set; }
        public DeveloperAndPublisher DeveloperPublisher { get; set; }
    }
}
