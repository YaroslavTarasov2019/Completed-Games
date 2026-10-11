using TL;
using WTelegram;


namespace GameCatalog.Api.Interfaces.Services;

public interface ITelegramReaderService
{
//    private string? Config(string what);

    Task StartAsync();

   // Task HandleUpdates(UpdatesBase updates);

}
