namespace GameCatalog.Api.Model
{
    public class AchievementPercentInShopWithShopName
    {
        public int ID { get; set; }
        public int GameId { get; set; }
        public int PlayerId { get; set; }
        public string Shop { get; set; } = string.Empty;
        public int Amount { get; set; }

    }
}
