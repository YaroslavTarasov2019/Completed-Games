using SiteServer.DataBaseModel;

namespace SiteServer.Model
{
    public class PlatformInfoCount
    {
        public required Platform PlatformInfo { get; set; }
        public int Count { get; set; }
    }
}
