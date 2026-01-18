using System.ComponentModel.DataAnnotations;

namespace SiteServer.DataBaseModel
{
    public class GameTag
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Id_Tag is required")]
        public int Id_Tag { get; set; }
    }
}