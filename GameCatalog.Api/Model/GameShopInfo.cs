namespace GameCatalog.Api.Model;

public class GameShopInfo
{
    public int GameId { get; set; }
    public string GameName { get; set; } = "";
    public string Epic { get; set; } = "";
    public string Steam { get; set; } = "";
    public string Uplay { get; set; } = "";
    public string NintendoSwitchEShop { get; set; } = "";
    public string NintendoSwitchCartridge { get; set; } = "";
    public string RockstarGamesLauncher { get; set; } = "";
    public string EAApp { get; set; } = "";
}

