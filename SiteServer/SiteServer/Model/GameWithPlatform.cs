using SiteServer.DataBaseModel;
using System.ComponentModel.DataAnnotations;

namespace SiteServer.Model
{
    public class GameWithPlatform
    {
        public int GameId { get; set; }
        public string Device { get; set; } = string.Empty;
        public string Emulator { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
    }
}
