namespace GameCatalog.Api.Model
{
    public class GetGroupGames
    {
        public required List<int> GamesId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
