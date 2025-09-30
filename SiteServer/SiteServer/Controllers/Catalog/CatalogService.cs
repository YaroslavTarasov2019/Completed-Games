using SiteServer.Model;
using SiteServer.Repository.Get_List_Repository;

namespace SiteServer.Controllers.Catalog
{
    public class CatalogService : ICatalogService
    {
        private readonly IGet_List_Repository _get_list_repository;

        public CatalogService(IGet_List_Repository get_list_repository)
        {
            _get_list_repository = get_list_repository;
        }

        public async Task<List<object>> GetGamesAsync()
        {
            List<CatalogModel> entities_all = await _get_list_repository.GetGamesWithDetailsAsync();

            var entities = entities_all.OrderBy(e => e.Serie).ThenBy(e => e.Year).ToList();

            for (int i = 0; i < entities.Count; i++)
            {
                int count = 0;
                while (true)
                {
                    if (System.IO.File.Exists($@"wwwroot\StaticFiles\{entities[i].ImagePath}[{count + 1}].jpg")) count++;
                    else
                    {
                        break;
                    }
                }
                entities[i].CountFile = count;
            }

            var data = new List<object>();

            foreach (var game in entities)
                data.Add(new { Id = game.Id, Name = game.Name, Serie = game.Serie, Year = game.Year, Image = game.Id, Count = game.Count });

            return data;
        }
    }
}
