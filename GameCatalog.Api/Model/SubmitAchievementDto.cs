using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitAchievementDto
    {
        public int GameId { get; set; }
        public int UserId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
