using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CommentForGame
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Text is required")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Created_At is required")]
        public DateTime Created_At { get; set; }

        [Required(ErrorMessage = "Updated_At is required")]
        public DateTime Updated_At { get; set; }
    }
}