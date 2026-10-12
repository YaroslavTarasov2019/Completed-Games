using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Game
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serie is required")]
        public int Serie { get; set; }

        [Required(ErrorMessage = "Year is required")]
        [Range(1990, 2030, ErrorMessage = "Please enter a valid year")]
        public int Year { get; set; }

        public ICollection<WannaReplayGame> WannaReplayGames { get; set; }
            = new List<WannaReplayGame>();

        public ICollection<WishList> Wishlists { get; set; }
            = new List<WishList>();

        public ICollection<AchievementPercentInShop> AchievementPercentInShops { get; set; }
            = new List<AchievementPercentInShop>();

    }
}