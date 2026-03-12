using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class OwnListGame
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }
        
        [Required(ErrorMessage = "Type is required")]
        public int Type { get; set; }
        
        [Required(ErrorMessage = "ID_Own is required")]
        public int ID_Own { get; set; }
    }
}
