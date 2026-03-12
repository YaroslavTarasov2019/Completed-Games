using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Abbreviation
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Original is required")]
        public string Original { get; set; } = string.Empty;

        [Required(ErrorMessage = "Value is required")]
        public string Value { get; set; } = string.Empty;
    }
}