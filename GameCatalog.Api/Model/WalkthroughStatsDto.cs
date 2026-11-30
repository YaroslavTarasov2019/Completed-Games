namespace GameCatalog.Api.Model
{
    public class WalkthroughStatsDto
    {
        public string Type { get; set; } = null!;
        public List<int> Players { get; set; } = new();
        public int Count { get; set; }
    }
}
