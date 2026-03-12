namespace GameCatalog.Api.Model
{
    public class CatalogData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Image { get; set; }
        public int Count { get; set; }
        public bool EpicY { get; set; } = false;
        public bool SteamY { get; set; } = false;
        public bool UplayY { get; set; } = false;
        public bool EpicD { get; set; } = false;
        public bool SteamD { get; set; } = false;
        public bool UplayD { get; set; } = false;
        public int GradeY { get; set; }
        public int GradeD { get; set; }
    }
}
