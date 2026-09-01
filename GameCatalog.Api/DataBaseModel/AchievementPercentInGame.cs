using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class AchievementPercentInGame
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public int Amount { get; set; }
    }
}