using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class GamePlatform
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Game is required")]
        public int Id_Game { get; set; }
               
        [Required(ErrorMessage = "Year is required")]
        [Range(1, 20, ErrorMessage = "Please enter a valid year")]
        public int Platform { get; set; }
    }
}