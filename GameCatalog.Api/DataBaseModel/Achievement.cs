using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Achievement
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Text is required")]
        public string Text { get; set; } = string.Empty;
    }
}