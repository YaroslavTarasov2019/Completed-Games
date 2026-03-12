namespace GameCatalog.Api.Interfaces.Services
{
    public interface IGOTYService
    {
        string[][] GetGamesGroupedByYearWithGotySign(int userId);
        string[] GetGamesByYearWithGotySign(int userId, int choosed_year);
        void SetNewGotyStatusByGame(string key, string param, string user);
    }
}
