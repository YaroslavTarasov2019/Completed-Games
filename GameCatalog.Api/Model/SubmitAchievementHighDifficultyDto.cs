using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitAchievementHighDifficultyDto
    {
        public int GameId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
