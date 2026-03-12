namespace GameCatalog.Api.Model
{
    public class Card
    {
        public int Id { get; set; }
        public int Id_Game { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public int Player { get; set; }
        public int Line { get; set; }
        public int Line_New { get; set; }
    }
}
