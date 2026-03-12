namespace GameCatalog.Api.Server.Model
{
    public class MyModel3
    {
        public int Type { get; set; }
        public required int[] ListOfGames { get; set; }
        public required int[] Own { get; set; }
    }
}