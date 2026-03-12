using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class CountryPublisherCount
    {
        public required Country Country { get; set; }
        public int PublisherCount { get; set; }
    }
}
