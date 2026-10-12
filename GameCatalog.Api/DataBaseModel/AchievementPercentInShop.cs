using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class AchievementPercentInShop
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "PlayerId is required")]
        public int PlayerId { get; set; }

        [Required(ErrorMessage = "ShopId is required")]
        public int ShopId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public int Amount { get; set; }


        
        public Game Game { get; set; }
    }
}