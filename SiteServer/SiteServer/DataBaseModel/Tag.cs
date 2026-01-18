using System.ComponentModel.DataAnnotations;

namespace SiteServer.DataBaseModel
{
    public class Tag
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Key]
        public int ID { get; set; }
    }
}