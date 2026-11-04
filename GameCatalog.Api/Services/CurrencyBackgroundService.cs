using GameCatalog.Api.Interfaces.Services;
using Microsoft.Extensions.Hosting;

namespace GameCatalog.Api.Services;

public class CurrencyBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<CurrencyBackgroundService> logger
) : Microsoft.Extensions.Hosting.BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRun = DateTime.Today.AddDays(1).AddHours(3);

            var delay = nextRun - now;

            await Task.Delay(delay, stoppingToken);

            try
            {
                using var scope = scopeFactory.CreateScope();

                var currencyService =
                    scope.ServiceProvider.GetRequiredService<ICurrencyService>();

                await currencyService.Update_currencies();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Currency update failed");
            }
        }
    }
}