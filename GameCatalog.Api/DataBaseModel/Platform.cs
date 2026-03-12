using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Platform
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Device { get; set; } = string.Empty;

        [Required(ErrorMessage = "Emulator is required")]
        public string Emulator { get; set; } = string.Empty;

        [Required(ErrorMessage = "Version is required")]
        public string Version { get; set; } = string.Empty;
    }
}