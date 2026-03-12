using System.Runtime.Serialization;

namespace GameCatalog.Api.Model
{
    public class CatalogModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ImagePath { get; set; }
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public string EpicY { get; set; } = string.Empty;
        public string SteamY { get; set; } = string.Empty;
        public string UplayY { get; set; } = string.Empty;
        public string EpicD { get; set; } = string.Empty;
        public string SteamD { get; set; } = string.Empty;
        public string UplayD { get; set; } = string.Empty;
        public int GradeY { get; set; }
        public int GradeD { get; set; }
    }
}
