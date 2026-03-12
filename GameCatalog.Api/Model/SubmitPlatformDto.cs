using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitPlatformDto
    {
        public int GameId { get; set; }
        public int NewPlatformId { get; set; }
    }
}
