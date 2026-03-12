using GameCatalog.Api.DataBaseModel;
using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.Model
{
    public class GameWithPlatform
    {
        public int GameId { get; set; }
        public string Device { get; set; } = string.Empty;
        public string Emulator { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
    }
}
