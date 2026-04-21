using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CountWalkthrough
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Value is required")]
        [Range(0, 100, ErrorMessage = "Please enter a valid grade")]
        public int Value { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = string.Empty;
    }
}