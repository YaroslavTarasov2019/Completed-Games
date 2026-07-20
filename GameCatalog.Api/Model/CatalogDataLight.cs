namespace GameCatalog.Api.Model
{
    public class CatalogDataLight
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public int Grade { get; set; }
    }
}
