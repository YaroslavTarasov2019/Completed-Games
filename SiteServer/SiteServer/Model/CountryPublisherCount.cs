using SiteServer.DataBaseModel;

namespace SiteServer.Model
{
    public class CountryPublisherCount
    {
        public required Country Country { get; set; }
        public int PublisherCount { get; set; }
    }
}
