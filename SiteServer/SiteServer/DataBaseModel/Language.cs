using System.ComponentModel.DataAnnotations;

namespace SiteServer.DataBaseModel
{
    public class Language
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
    }
}