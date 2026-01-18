using Microsoft.AspNetCore.Mvc;
using SiteServer.Interfaces.Repository;
using SiteServer.Interfaces.Services;
using SiteServer.Model;
using SiteServer.Services;

namespace SiteServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IGet_List_Repository _get_list_repository;

        private readonly IHomeService _homeService;

        public AdminController(IHomeService homeService, IGet_List_Repository get_list_repository)
        {
            _homeService = homeService;

            _get_list_repository = get_list_repository;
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

            List<IDictionary<string, object>> a1 = _get_list_repository.Abbreviation_ModelRet();
            List<IDictionary<string, object>> a2 = _get_list_repository.Achievement_ModelRet();
            List<IDictionary<string, object>> a3 = _get_list_repository.Comment_ModelRet();
            List<IDictionary<string, object>> a4 = _get_list_repository.Company_ModelRet();
            List<IDictionary<string, object>> a5 = _get_list_repository.Country_ModelRet();
            List<IDictionary<string, object>> a6 = _get_list_repository.CountWalktrough_ModelRet();
            List<IDictionary<string, object>> a7 = _get_list_repository.CustomGroup_ModelRet();
            List<IDictionary<string, object>> a8 = _get_list_repository.CustomGroupListGameTierList_ModelRet();
            List<IDictionary<string, object>> a9 = _get_list_repository.CustomRatingGroup_ModelRet();
            List<IDictionary<string, object>> a10 = _get_list_repository.CustomRatingGroupListGame_ModelRet();
            List<IDictionary<string, object>> a11 = _get_list_repository.DeveloperAndPublisher_ModelRet();
            List<IDictionary<string, object>> a12 = _get_list_repository.DLC_ModelRet();
            List<IDictionary<string, object>> a13 = _get_list_repository.GameLanguage_ModelRet();
            List<IDictionary<string, object>> a14 = _get_list_repository.GameOfTheYear_ModelRet();
            List<IDictionary<string, object>> a15 = _get_list_repository.GamePlatform_ModelRet();
            List<IDictionary<string, object>> a16 = _get_list_repository.GameTag_ModelRet();
            List<IDictionary<string, object>> a17 = _get_list_repository.Grade_ModelRet();
            List<IDictionary<string, object>> a18 = _get_list_repository.ImageFile_ModelRet();
            List<IDictionary<string, object>> a19 = _get_list_repository.ImportantWord_ModelRet();
            List<IDictionary<string, object>> a20 = _get_list_repository.Language_ModelRet();
            List<IDictionary<string, object>> a21 = _get_list_repository.ListGame_ModelRet();
            List<IDictionary<string, object>> a22 = _get_list_repository.Note_ModelRet();
            List<IDictionary<string, object>> a23 = _get_list_repository.Own_ModelRet();
            List<IDictionary<string, object>> a24 = _get_list_repository.OwnListGame_ModelRet();
            List<IDictionary<string, object>> a25 = _get_list_repository.Platform_ModelRet();
            List<IDictionary<string, object>> a26 = _get_list_repository.ReleaseDate_ModelRet();
            List<IDictionary<string, object>> a27 = _get_list_repository.Serie_ModelRet();
            List<IDictionary<string, object>> a28 = _get_list_repository.Setting_ModelRet();
            List<IDictionary<string, object>> a29 = _get_list_repository.Tag_ModelRet();
            List<IDictionary<string, object>> a30 = _get_list_repository.WannaReplayGame_ModelRet();
            List<IDictionary<string, object>> a31 = _get_list_repository.Wishlist_ModelRet();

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
