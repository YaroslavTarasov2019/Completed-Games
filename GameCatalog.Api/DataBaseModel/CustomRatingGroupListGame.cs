using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CustomRatingGroupListGame
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "CustomRatingGroupId is required")]
        public int CustomRatingGroupId { get; set; }
    }
}
