namespace GameCatalog.Api.Model
{
    public class CatalogData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public bool Epic { get; set; } = false;
        public bool Steam { get; set; } = false;
        public bool Uplay { get; set; } = false;
        public int Grade { get; set; }
    }
}


namespace GameCatalog.Api.Model
{
    public class CatalogDataShort
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Year { get; set; }
    }
}
