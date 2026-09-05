namespace GameCatalog.Api.Model
{
    public class ExchangeRate
    {
        public string Date { get; set; } = "";
        public string Base { get; set; } = "";
        public string Quote { get; set; } = "";
        public decimal Rate { get; set; }
    }
}