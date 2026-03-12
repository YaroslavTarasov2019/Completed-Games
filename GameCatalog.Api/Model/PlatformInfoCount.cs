using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class PlatformInfoCount
    {
        public required Platform PlatformInfo { get; set; }
        public int Count { get; set; }
    }
}
