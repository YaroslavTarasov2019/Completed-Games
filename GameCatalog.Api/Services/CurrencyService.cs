using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Services;

public class CurrencyService(IGet_List_Repository get_list_repository, IUpdate_Repository update_Repository) : ICurrencyService
{
    private async Task<decimal?> GetExchangeRate(string from, string to)
    {
        using HttpClient client = new HttpClient();

        try
        {
            var response = await client.GetFromJsonAsync<ExchangeRate>(
                $"https://api.frankfurter.dev/v2/rate/{from}/{to}"
            );

            return response?.Rate;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[CURRENCY ERROR] {from} -> {to}: {ex.Message}");
            return null;
        }
        catch (TaskCanceledException ex)
        {
            Console.WriteLine($"[CURRENCY TIMEOUT] {from} -> {to}: {ex.Message}");
            return null;
        }
    }

    public async Task Update_currencies()
    {
        List<Currency> data = get_list_repository.GetTable_currency();

        foreach (var d in data)
        {
            Console.WriteLine($"BEFORE: {d.Id} {d.Name}");

            if (d.Name != "SEK")
            {
                decimal? rate = await GetExchangeRate(d.Name, "SEK");

                if (rate == null)
                {
                    Console.WriteLine($"Skipping update for {d.Name}: exchange rate unavailable.");
                    continue;
                }

                try
                {
                    update_Repository.Update_currency_ByRateToSEK(d, rate.Value);

                    Console.WriteLine($"RATE: {d.Name} -> SEK = {rate}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("UPDATE ERROR:");
                    Console.WriteLine(ex.ToString());
                }

                Console.WriteLine($"AFTER UPDATE: {d.Id} {d.Name}");
            }
        }

        Console.WriteLine("FINISHED");
    }
}
