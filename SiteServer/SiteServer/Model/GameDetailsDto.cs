using SiteServer.DataBaseModel;

namespace SiteServer.Model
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
        public List<string> developers { get; set; }
        public List<string> publishers { get; set; }
        public List<string> gameLanguages { get; set; }
        public List<DLC> dlcsY { get; set; }
        public List<DLC> dlcsD { get; set; }
        public List<Achievement> achievementsY { get; set; }
        public List<Achievement> achievementsD { get; set; }
        public List<string> device { get; set; }
        public List<string> emulator { get; set; }
        public List<string> version { get; set; }
        public List<GameWithPlatform> platform { get; set; }
    }
}
