using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitAchievementInGameDto
    {
        public int GameId { get; set; }
        public int Value { get; set; }
    }
}
