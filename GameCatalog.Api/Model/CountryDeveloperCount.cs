using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class CountryDeveloperCount
    {
        public required Country Country { get; set; }
        public int DeveloperCount { get; set; }
    }
}
