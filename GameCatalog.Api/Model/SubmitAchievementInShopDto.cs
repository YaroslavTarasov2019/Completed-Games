using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitAchievementInShopDto
    {
        public int GameId { get; set; }
        public int ShopId { get; set; }
    }
}
