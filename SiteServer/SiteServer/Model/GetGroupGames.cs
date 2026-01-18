namespace SiteServer.Model
{
    public class GetGroupGames
    {
        public List<int> GamesId { get; set; }
        public string GroupName { get; set; }
        public int UserId { get; set; }
    }
}
