using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class WannaReplayGame
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public required string Status { get; set; }




        public Game Game { get; set; }

    }
}