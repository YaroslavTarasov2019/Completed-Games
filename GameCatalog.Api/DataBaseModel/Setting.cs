using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Setting
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Property is required")]
        public string Property { get; set; } = string.Empty;

        [Required(ErrorMessage = "Value is required")]
        public string Value { get; set; } = string.Empty;
    }
}