using System.ComponentModel.DataAnnotations;

namespace SiteServer.DataBaseModel
{
    public class OwnListGame
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }
        
        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "ID_Own is required")]
        public int ID_Own { get; set; }
    }
}
