using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Model;
using GameCatalog.Api.Services;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IGet_List_Repository _get_list_repository;
        private readonly IGenericTableRepository _genericTableRepository;

        private readonly IHomeService _homeService;

        public AdminController(IHomeService homeService, IGet_List_Repository get_list_repository, IGenericTableRepository genericTableRepository)
        {
            _homeService = homeService;

            _get_list_repository = get_list_repository;
            _genericTableRepository = genericTableRepository;
        }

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

            List<IDictionary<string, object>> a1 = _genericTableRepository.GetTable<Abbreviation>();
            List<IDictionary<string, object>> a2 = _genericTableRepository.GetTable<Achievement>();
            List<IDictionary<string, object>> a3 = _genericTableRepository.GetTable<Comment>();
            List<IDictionary<string, object>> a4 = _genericTableRepository.GetTable<Company>();
            List<IDictionary<string, object>> a5 = _genericTableRepository.GetTable<Country>();
            List<IDictionary<string, object>> a6 = _genericTableRepository.GetTable<CountWalkthrough>();
            List<IDictionary<string, object>> a7 = _genericTableRepository.GetTable<CustomGroup>();
            List<IDictionary<string, object>> a8 = _genericTableRepository.GetTable<CustomGroupListGameTierList>();
            List<IDictionary<string, object>> a9 = _genericTableRepository.GetTable<CustomRatingGroup>();
            List<IDictionary<string, object>> a10 = _genericTableRepository.GetTable<CustomRatingGroupListGame>();
            List<IDictionary<string, object>> a11 = _genericTableRepository.GetTable<DeveloperAndPublisher>();
            List<IDictionary<string, object>> a12 = _genericTableRepository.GetTable<DLC>();
            List<IDictionary<string, object>> a13 = _genericTableRepository.GetTable<GameLanguage>();
            List<IDictionary<string, object>> a14 = _genericTableRepository.GetTable<GameOfTheYear>();
            List<IDictionary<string, object>> a15 = _genericTableRepository.GetTable<GamePlatform>();
            List<IDictionary<string, object>> a16 = _genericTableRepository.GetTable<GameTag>();
            List<IDictionary<string, object>> a17 = _genericTableRepository.GetTable<Grade>();
            List<IDictionary<string, object>> a18 = _genericTableRepository.GetTable<ImageFile>();
            List<IDictionary<string, object>> a19 = _genericTableRepository.GetTable<ImportantWord>();
            List<IDictionary<string, object>> a20 = _genericTableRepository.GetTable<Language>();
            List<IDictionary<string, object>> a21 = _genericTableRepository.GetTable<ListGame>();
            List<IDictionary<string, object>> a22 = _genericTableRepository.GetTable<Note>();
            List<IDictionary<string, object>> a23 = _genericTableRepository.GetTable<Own>();
            List<IDictionary<string, object>> a24 = _genericTableRepository.GetTable<OwnListGame>();
            List<IDictionary<string, object>> a25 = _genericTableRepository.GetTable<Platform>();
            List<IDictionary<string, object>> a26 = _genericTableRepository.GetTable<ReleaseDate>();
            List<IDictionary<string, object>> a27 = _genericTableRepository.GetTable<Serie>();
            List<IDictionary<string, object>> a28 = _genericTableRepository.GetTable<Setting>();
            List<IDictionary<string, object>> a29 = _genericTableRepository.GetTable<Tag>();
            List<IDictionary<string, object>> a30 = _genericTableRepository.GetTable<WannaReplayGame>();
            List<IDictionary<string, object>> a31 = _genericTableRepository.GetTable<WishList>();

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
}
