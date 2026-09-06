using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController(
    IGenericTableRepository genericTableRepository
    ) : Controller
{

    public string OpenList(List<IDictionary<string, object>> a1, string table_name)
    {
        if (a1.Count == 0)
            return "";

        string a = "";

        a += $"table: {table_name}\n";

        var dict = a1.Last();

        a += $"header: ";
        foreach (var kvp in dict)
        {
            a += $"{kvp.Key},";
        }
        a += "\n";

        a += $"data start:\n";
        foreach (var dict2 in a1)
        {
            foreach (var kvp in dict2)
            {
                a += $"{kvp.Value},";
            }
            a += "\n";
        }
        a += $"data end:\n";
        a += "\n";

        return a;
    }

    [HttpPost("func")]
    public async Task<FileStreamResult> Func()
    {
        //  await _changeService.CreateGroup(request);

        List<IDictionary<string, object>> a1 = genericTableRepository.GetTable<Abbreviation>();
        List<IDictionary<string, object>> a2 = genericTableRepository.GetTable<Achievement>();
        List<IDictionary<string, object>> a3 = genericTableRepository.GetTable<Comment>();
        List<IDictionary<string, object>> a4 = genericTableRepository.GetTable<Company>();
        List<IDictionary<string, object>> a5 = genericTableRepository.GetTable<Country>();
        List<IDictionary<string, object>> a6 = genericTableRepository.GetTable<CountWalkthrough>();
        List<IDictionary<string, object>> a7 = genericTableRepository.GetTable<CustomGroup>();
        List<IDictionary<string, object>> a8 = genericTableRepository.GetTable<CustomGroupListGameTierList>();
        List<IDictionary<string, object>> a9 = genericTableRepository.GetTable<CustomRatingGroup>();
        List<IDictionary<string, object>> a10 = genericTableRepository.GetTable<CustomRatingGroupListGame>();
        List<IDictionary<string, object>> a11 = genericTableRepository.GetTable<DeveloperAndPublisher>();
        List<IDictionary<string, object>> a12 = genericTableRepository.GetTable<DLC>();
        List<IDictionary<string, object>> a13 = genericTableRepository.GetTable<GameLanguage>();
        List<IDictionary<string, object>> a14 = genericTableRepository.GetTable<GameOfTheYear>();
        List<IDictionary<string, object>> a15 = genericTableRepository.GetTable<GamePlatform>();
        List<IDictionary<string, object>> a16 = genericTableRepository.GetTable<GameTag>();
        List<IDictionary<string, object>> a17 = genericTableRepository.GetTable<Grade>();
        List<IDictionary<string, object>> a18 = genericTableRepository.GetTable<ImageFile>();
        List<IDictionary<string, object>> a19 = genericTableRepository.GetTable<ImportantWord>();
        List<IDictionary<string, object>> a20 = genericTableRepository.GetTable<Language>();
        List<IDictionary<string, object>> a21 = genericTableRepository.GetTable<Game>();
        List<IDictionary<string, object>> a22 = genericTableRepository.GetTable<Note>();
        List<IDictionary<string, object>> a23 = genericTableRepository.GetTable<Own>();
        List<IDictionary<string, object>> a24 = genericTableRepository.GetTable<OwnListGame>();
        List<IDictionary<string, object>> a25 = genericTableRepository.GetTable<Platform>();
        List<IDictionary<string, object>> a26 = genericTableRepository.GetTable<ReleaseDate>();
        List<IDictionary<string, object>> a27 = genericTableRepository.GetTable<Serie>();
        List<IDictionary<string, object>> a28 = genericTableRepository.GetTable<Setting>();
        List<IDictionary<string, object>> a29 = genericTableRepository.GetTable<Tag>();
        List<IDictionary<string, object>> a30 = genericTableRepository.GetTable<WannaReplayGame>();
        List<IDictionary<string, object>> a31 = genericTableRepository.GetTable<WishList>();

        string a = "";

        a += OpenList(a1, "abbreviation");
        a += OpenList(a2, "achievement");
        a += OpenList(a3, "comment");
        a += OpenList(a4, "company");
        a += OpenList(a5, "country");
        a += OpenList(a6, "countwalktrough");
        a += OpenList(a7, "customgroup");
        a += OpenList(a8, "customgrouplistgametierlist");
        a += OpenList(a9, "customratinggroup");
        a += OpenList(a10, "customratinggrouplistgame");
        a += OpenList(a11, "developerandpublisher");
        a += OpenList(a12, "dlc");
        a += OpenList(a13, "gamelanguage");
        a += OpenList(a14, "gamepftheyear");
        a += OpenList(a15, "gameplatform");
        a += OpenList(a16, "gametag");
        a += OpenList(a17, "grade");
        a += OpenList(a18, "imagefile");
        a += OpenList(a19, "importantword");
        a += OpenList(a20, "language");
        a += OpenList(a21, "listgame");
        a += OpenList(a22, "note");
        a += OpenList(a23, "own");
        a += OpenList(a24, "ownlistgame");
        a += OpenList(a25, "platform");
        a += OpenList(a26, "releasedate");
        a += OpenList(a27, "serie");
        a += OpenList(a28, "setting");
        a += OpenList(a29, "tag");
        a += OpenList(a30, "wannareplaygame");
        a += OpenList(a31, "wishlist");



        var stream = new MemoryStream();
        var writer = new StreamWriter(stream);
        writer.Write(a);
        writer.Flush();
        stream.Position = 0;

        return File(stream, "text/plain", "test.txt");
    }
}
