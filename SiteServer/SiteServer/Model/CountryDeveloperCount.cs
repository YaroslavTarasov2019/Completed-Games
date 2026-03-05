using SiteServer.DataBaseModel;

namespace SiteServer.Model
{
    public class CountryDeveloperCount
    {
        public required Country Country { get; set; }
        public int DeveloperCount { get; set; }
    }
}
