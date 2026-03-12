using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class ReleaseDate
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Platform_Name is required")]
        public string Platform_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Day is required")]
        public int Day { get; set; }

        [Required(ErrorMessage = "Month is required")]
        public int Month { get; set; }

        [Required(ErrorMessage = "Year is required")]
        public int Year { get; set; }
    }
}