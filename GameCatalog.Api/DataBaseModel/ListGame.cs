using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class ListGame
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serie is required")]
        public int Serie { get; set; }

        [Required(ErrorMessage = "Year is required")]
        [Range(1990, 2030, ErrorMessage = "Please enter a valid year")]
        public int Year { get; set; }

    }
}