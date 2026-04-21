using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CountPlayer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Id_Count is required")]
        public int CountId { get; set; }

        [Required(ErrorMessage = "Id_Player is required")]
        public int Player { get; set; }

    }
}