using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class ImageFile
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "NameFile is required")]
        public string NameFile { get; set; } = string.Empty;
    }
}