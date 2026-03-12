using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class ImportantWord
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Word is required")]
        public string Word { get; set; } = string.Empty;
    }
}