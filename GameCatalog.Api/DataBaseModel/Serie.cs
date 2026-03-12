using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Serie
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Value is required")]
        public string Value { get; set; } = string.Empty;
    }
}