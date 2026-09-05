using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class GameDetailsDto
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public int serie { get; set; }
        public int year { get; set; }
        public int image { get; set; }
        public int? count { get; set; }
        public int? gradeY { get; set; }
        public int? gradeD { get; set; }
        public List<string> developers { get; set; } = new();
        public List<string> publishers { get; set; } = new();
        public List<string> gameLanguages { get; set; } = new();
        public List<DLC> dlcs { get; set; } = new();
        public List<Achievement> achievements { get; set; } = new();
        public List<AchievementPercentInShop> achievementsinshop { get; set; } = new();
        public List<AchievementPercentInGame> achievementsingame { get; set; } = new();
        public List<AchievementHighDifficulty> achievementshighdifficulty { get; set; } = new();
        public List<GameWithPlatform> platform { get; set; } = new();
    }
}
