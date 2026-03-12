using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Comment
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        public string Date { get; set; } = string.Empty;
    }
}