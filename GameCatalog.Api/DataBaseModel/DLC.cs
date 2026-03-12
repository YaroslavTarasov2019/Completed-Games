using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class DLC
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Count is required")]
        public int Count { get; set; }
    }
}