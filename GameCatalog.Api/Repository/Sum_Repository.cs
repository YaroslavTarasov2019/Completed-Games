using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository;

public class Sum_Repository(DBContext context) : ISum_Repository
{
    public double Sum_own_price_ByPlayer(int playerId)
    {
        return context.Own.Where(p => p.Player == playerId).Sum(u => u.Price);
    }

    public double Sum_own_price_ByPlayerandShop(int userId, int shop)
    {
        return context.Own.Where(p => p.Player == userId && p.Shop == shop).Sum(u => u.Price);
    }

    public double Sum_own_price_ByPlayerandShopAndUsingCurrency(int userId, int shop)
    {
        List<Currency> cur = context.Currency.ToList();

        double uahRate = (double)cur.First(c => c.Id == 2).Rate_to_sek;
        double eurRate = (double)cur.First(c => c.Id == 3).Rate_to_sek;

        return context.Own
            .Where(p => p.Player == userId && p.Shop == shop)
            .Sum(u => u.Currency == 1
                ? u.Price
                : u.Currency == 2
                    ? u.Price * uahRate
                    : u.Currency == 3
                        ? u.Price * eurRate
                        : 0);
    }

    public int Sum_walkthrough_count()
    {
        return context.CountWalkthrough.Sum(u => u.Value);
    }

    public int Sum_ById_Game_countWalkthrough(int id_game)
    {
        return context.CountWalkthrough.Where(x => x.Id_Game == id_game).Sum(u => u.Value);
    }

}
