namespace GameCatalog.Api.Model
{
    class OwnershipRecord
    {
        public int GameId { get; set; }
        public string GameName { get; set; } = string.Empty;
        public string Epic { get; set; } = string.Empty;
        public string Steam { get; set; } = string.Empty;
        public string Uplay { get; set; } = string.Empty;
    }
}
