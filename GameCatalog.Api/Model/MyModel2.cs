namespace GameCatalog.Api.Server.Model
{
    public class MyModel2
    {
        public string Name { get; set; } = string.Empty;
        public int Shop { get; set; }
        public float Price { get; set; }
        public string Date { get; set; } = string.Empty;
        public int Player { get; set; }
        public int Currency { get; set; }
        public required int[] ListOfGames { get; set; }
    }
}