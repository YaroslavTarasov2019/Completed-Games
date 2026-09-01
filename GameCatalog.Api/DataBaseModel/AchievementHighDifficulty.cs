using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class AchievementHighDifficulty
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Id_Game is required")]
        public int Id_Game { get; set; }

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "DifficultyName is required")]
        public string DifficultyName { get; set; } = string.Empty;
    }
}