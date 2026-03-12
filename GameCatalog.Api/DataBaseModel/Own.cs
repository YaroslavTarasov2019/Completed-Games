using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class Own
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Game is required")]
        public string Game { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shop is required")]
        public int Shop { get; set; }

        [Required(ErrorMessage = "Price is required")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Date is required")]
        public string Date { get; set; } = string.Empty;

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "Currency is required")]
        public string Currency { get; set; } = string.Empty;
    }
}
