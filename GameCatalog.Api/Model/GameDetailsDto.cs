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
        public List<DLC> dlcsY { get; set; } = new();
        public List<DLC> dlcsD { get; set; } = new();
        public List<Achievement> achievementsY { get; set; } = new();
        public List<Achievement> achievementsD { get; set; } = new();
        public List<string> device { get; set; } = new();
        public List<string> emulator { get; set; } = new();
        public List<string> version { get; set; } = new();
        public List<GameWithPlatform> platform { get; set; } = new();
    }
}
