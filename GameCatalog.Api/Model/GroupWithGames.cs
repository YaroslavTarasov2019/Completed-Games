namespace GameCatalog.Api.Model
{
    internal class GroupWithGames
    {
        public int GroupId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Player { get; set; }
        public int Grade { get; set; }
        public required List<int> GameIds { get; set; }
    }
}
