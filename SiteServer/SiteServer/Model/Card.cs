namespace SiteServer.Model
{
    public class Card
    {
        public int Id { get; set; }
        public int Id_Game { get; set; }
        public string Name { get; set; }
        public string Fullname { get; set; }
        public int Player { get; set; }
        public int Line { get; set; }
        public int Line_New { get; set; }
    }
}
