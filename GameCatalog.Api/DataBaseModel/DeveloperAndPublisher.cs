using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class DeveloperAndPublisher
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public int Type { get; set; }
        
        [Required(ErrorMessage = "ID_Company is required")]
        public int Id_Company { get; set; }      
    }
}