using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Services
{
    public class TableService : ITableService
    {
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGenericTableRepository _genericTableRepository;
        private readonly IGameCacheService _gameCacheService;

        public TableService(IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository, IGet_List_Repository get_List_Repository, IGenericTableRepository genericTableRepository, IGameCacheService gameCacheService)
        {
            _add_To_DataBase = add_To_DataBase;
            _get_One_Repository = get_One_Repository;
            _get_List_Repository = get_List_Repository;
            _genericTableRepository = genericTableRepository;
            _gameCacheService = gameCacheService;
        }

        private async void AddListGame(TableRow data)
        {
            _add_To_DataBase.Add_To(new TableRow { Table = data.Table, Value1 = data.Value1, Value2 = data.Value2, Value3 = data.Value3, Value4 = null, Value5 = null, Value6 = null });
            await _gameCacheService.InvalidateAsync();
        }

        private static int ToInt(string s) => int.TryParse(s, out var i) ? i : 0;

        public void AddRowDB(TableRow data)
        {
            Dictionary<string, Action<TableRow>> _addActions = new Dictionary<string, Action<TableRow>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = AddListGame,
                ["country"] = m => _add_To_DataBase.Add_To(data),
                ["developerandpublisher"] = m => _add_To_DataBase.Add_To(data),
                ["dlc"] = m => _add_To_DataBase.Add_To(data),
                ["gameplatform"] = m => _add_To_DataBase.Add_To(data),
                ["own"] = m => _add_To_DataBase.Add_To(data),
                ["ownListGame"] = m => _add_To_DataBase.Add_To(data),
                ["platform"] = m => _add_To_DataBase.Add_To(data),
                ["setting"] = m => _add_To_DataBase.Add_To(data),
                ["comment"] = m => _add_To_DataBase.Add_To(data),
                ["language"] = m => _add_To_DataBase.Add_To(data),
                ["company"] = m => _add_To_DataBase.Add_To(data),
                ["gamelanguage"] = m => _add_To_DataBase.Add_To(data),
                ["grade"] = m => _add_To_DataBase.Add_To(data),
                ["countWalktrough"] = m => _add_To_DataBase.Add_To(data),
                ["serie"] = m => _add_To_DataBase.Add_To(data),
                ["importantWord"] = m => _add_To_DataBase.Add_To(data),
                ["achievement"] = m => _add_To_DataBase.Add_To(data),
            };

            if (_addActions.TryGetValue(data.Table.ToString(), out var action))
                action(data);    
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton)
        {
            var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = _genericTableRepository.GetTable<Game>,
                ["country"] = _genericTableRepository.GetTable<Country>,
                ["developerandpublisher"] = _genericTableRepository.GetTable<DeveloperAndPublisher>,
                ["dlc"] = _genericTableRepository.GetTable<DLC>,
                ["gameplatform"] = _genericTableRepository.GetTable<GamePlatform>,
                ["own"] = _genericTableRepository.GetTable<Own>,
                ["ownListGame"] = _genericTableRepository.GetTable<OwnListGame>,
                ["platform"] = _genericTableRepository.GetTable<Platform>,
                ["setting"] = _genericTableRepository.GetTable<Setting>,
                ["comment"] = _genericTableRepository.GetTable<Comment>,
                ["company"] = _genericTableRepository.GetTable<Company>,
                ["language"] = _genericTableRepository.GetTable<Language>,
                ["gamelanguage"] = _genericTableRepository.GetTable<GameLanguage>,
                ["grade"] = _genericTableRepository.GetTable<Grade>,
                ["countWalktrough"] = _genericTableRepository.GetTable<CountWalkthrough>,
                ["countPlayer"] = _genericTableRepository.GetTable<CountPlayer>,
                ["serie"] = _genericTableRepository.GetTable<Serie>,
                ["importantWord"] = _genericTableRepository.GetTable<ImportantWord>,
                ["achievement"] = _genericTableRepository.GetTable<Achievement>,
                ["wishlist"] = _genericTableRepository.GetTable<WishList>
            };

            return actions.TryGetValue(submitButton, out var func)
                ? func()
                : Enumerable.Empty<IDictionary<string, object>>();
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByNameCropped(string submitButton)
        {
            var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = _get_List_Repository.Game_ModelRetCropped,
                ["own"] = _get_List_Repository.Own_ModelRetCropped
            };

            return actions.TryGetValue(submitButton, out var func)
                ? func()
                : Enumerable.Empty<IDictionary<string, object>>();
        }
    }
}
