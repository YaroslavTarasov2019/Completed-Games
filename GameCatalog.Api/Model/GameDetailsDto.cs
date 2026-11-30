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
        public List<WalkthroughStatsDto> walkthroughStats { get; set; } = new();
        public int? gradeY { get; set; }
        public int? gradeD { get; set; }
        public List<IdAndValue> developers { get; set; } = new();
        public List<IdAndValue> publishers { get; set; } = new();
        public List<IdAndValue> gameLanguages { get; set; } = new();
        public List<DLC> dlcs { get; set; } = new();
        public List<Achievement> achievements { get; set; } = new();
        public List<AchievementPercentInShopWithShopName> achievementsinshop { get; set; } = new();
        public List<AchievementPercentInGame> achievementsingame { get; set; } = new();
        public List<AchievementHighDifficulty> achievementshighdifficulty { get; set; } = new();
        public List<GameWithPlatform> platform { get; set; } = new();
        public List<OwnDetails> own { get; set; } = new();
    }

    public class IdAndValue
    {
        public int id { get; set; }
        public string value { get; set; } = string.Empty;
    }

    public class OwnDetails
    {
        public int id { get; set; }
        public string game { get; set; } = string.Empty;
        public string shop { get; set; } = string.Empty;
        public double price { get; set; }
        public string currency { get; set; } = string.Empty;
        public string date { get; set; } = string.Empty;
    }
}
