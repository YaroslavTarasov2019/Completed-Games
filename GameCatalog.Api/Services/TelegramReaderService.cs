using GameCatalog.Api.Interfaces.Services;
using TL;
using WTelegram;

namespace GameCatalog.Api.Services;

public class TelegramReaderService : ITelegramReaderService
{
    private readonly IConfiguration _configuration;
    private readonly Client _client;

    public TelegramReaderService(IConfiguration configuration)
    {
        _configuration = configuration;
        _client = new WTelegram.Client(Config);
    }

    private const long CHAT_ID = 1756426703;

    private string? Config(string what)
    {
        if (what == "api_id") return _configuration["Telegram:ApiId"];
        if (what == "api_hash") return _configuration["Telegram:ApiHash"];
        if (what == "phone_number") return _configuration["Telegram:PhoneNumber"];
        if (what == "verification_code") { Console.Write("Code: "); return Console.ReadLine(); }
        if (what == "first_name") return null;
        if (what == "last_name") return null;
        if (what == "password") return null;
        return null;
    }

    public async Task StartAsync()
    {
        await _client.ConnectAsync();
        var user = await _client.LoginUserIfNeeded();

        Console.WriteLine($"We are logged-in as {user.username ?? user.first_name + " " + user.last_name} (id {user.id})");

        _client.OnUpdates += HandleUpdate;

        Console.WriteLine("Telegram listener started.");
    }

    private Task HandleUpdate(UpdatesBase updates)
    {
        foreach (var update in updates.UpdateList)
        {
            if (update is UpdateNewChannelMessage channelMessage)
            {
                if (channelMessage.message is Message message && channelMessage.message.Peer is PeerChannel peerChannel && peerChannel.channel_id == CHAT_ID)
                {
                    Console.WriteLine($"channel_id: {channelMessage.message.Peer}");

                    Console.WriteLine($"sender_id: {message.From?.ID}");
                    Console.WriteLine($"sender type: {message.From?.GetType()}");
                    Console.WriteLine($"TEXT: {message.message}");
                    Console.WriteLine(new string('-', 50));
                }
            }
        }

        return Task.CompletedTask;
    }
}