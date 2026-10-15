using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameCatalog.Api.Model
{
    public class SubmitOwnDto
    {
        public int GameId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ShopId { get; set; }
        public int CurrencyId { get; set; }
        public double Price { get; set; }
        public string Date { get; set; } = string.Empty;
        public int TypeId { get; set; }
    }
}
