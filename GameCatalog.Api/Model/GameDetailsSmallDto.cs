namespace GameCatalog.Api.Model
{
    public class GameDetailsSmallDto
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public int year { get; set; }
        public int image { get; set; }
        public int? count { get; set; }
        public int? gradeY { get; set; }
        public int? gradeD { get; set; }
    }
}
