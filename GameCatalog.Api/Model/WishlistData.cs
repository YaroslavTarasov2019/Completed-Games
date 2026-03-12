namespace GameCatalog.Api.Model
{
    public class WishlistData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Image { get; set; }
        public int Count { get; set; }
    }
}
