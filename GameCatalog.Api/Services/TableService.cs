using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Services
{
    public class TableService : ITableService
    {
        private readonly IAdd_To_DataBase _add_To_DataBase;
        private readonly IGet_One_Repository _get_One_Repository;
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGenericTableRepository _genericTableRepository;

        public TableService(IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository, IGet_List_Repository get_List_Repository, IGenericTableRepository genericTableRepository)
        {
            _add_To_DataBase = add_To_DataBase;
            _get_One_Repository = get_One_Repository;
            _get_List_Repository = get_List_Repository;
            _genericTableRepository = genericTableRepository;
        }

        private void AddListGame(MyModel m)
        {
            _add_To_DataBase.Add_To(new MyModel {Table= m.Table, Value1 = m.Value1, Value2 = m.Value2, Value3 = m.Value3, Value4 = null, Value5 = null, Value6 = null });
            int gameId = _get_One_Repository.GetIdOfGameByName(m.Value1);
            _add_To_DataBase.Add_To(new MyModel {Table= m.Table, Value1 = gameId.ToString(), Value2 = 3.ToString(), Value3 = 0.ToString(), Value4 = null, Value5 = null, Value6 = null } );
            _add_To_DataBase.Add_To(new MyModel {Table=m.Table, Value1 = gameId.ToString(), Value2 = 4.ToString(), Value3 = 0.ToString(), Value4 = null, Value5 = null, Value6 = null } );
            _add_To_DataBase.Add_To(new MyModel {Table=m.Table, Value1 = gameId.ToString(), Value2 = 0.ToString(), Value3 = null, Value4 = null, Value5 = null, Value6 = null } );
        }

        private static int ToInt(string s) => int.TryParse(s, out var i) ? i : 0;

        public void AddRowDB(MyModel model)
        {
            Dictionary<string, Action<MyModel>> _addActions = new Dictionary<string, Action<MyModel>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = AddListGame,
                ["country"] = m => _add_To_DataBase.Add_To(model),
                ["developerandpublisher"] = m => _add_To_DataBase.Add_To(model),
                ["dlc"] = m => _add_To_DataBase.Add_To(model),
                ["gameplatform"] = m => _add_To_DataBase.Add_To(model),
                ["own"] = m => _add_To_DataBase.Add_To(model),
                ["ownListGame"] = m => _add_To_DataBase.Add_To(model),
                ["platform"] = m => _add_To_DataBase.Add_To(model),
                ["setting"] = m => _add_To_DataBase.Add_To(model),
                ["comment"] = m => _add_To_DataBase.Add_To(model),
                ["language"] = m => _add_To_DataBase.Add_To(model),
                ["company"] = m => _add_To_DataBase.Add_To(model),
                ["gamelanguage"] = m => _add_To_DataBase.Add_To(model),
                ["grade"] = m => _add_To_DataBase.Add_To(model),
                ["countWalktrough"] = m => _add_To_DataBase.Add_To(model),
                ["serie"] = m => _add_To_DataBase.Add_To(model),
                ["importantWord"] = m => _add_To_DataBase.Add_To(model),
                ["achievement"] = m => _add_To_DataBase.Add_To(model),
            };

            if (_addActions.TryGetValue(model.Table.ToString(), out var action))
                action(model);    
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton)
        {
            var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["listgame"] = _genericTableRepository.GetTable<ListGame>,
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
                ["imagefile"] = _genericTableRepository.GetTable<Company>, // ошибка
                ["gamelanguage"] = _genericTableRepository.GetTable<GameLanguage>,
                ["grade"] = _genericTableRepository.GetTable<Grade>,
                ["countWalktrough"] = _genericTableRepository.GetTable<CountWalkthrough>,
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
                ["listgame"] = _get_List_Repository.ListGame_ModelRetCropped,
                ["own"] = _get_List_Repository.Own_ModelRetCropped
            };

            return actions.TryGetValue(submitButton, out var func)
                ? func()
                : Enumerable.Empty<IDictionary<string, object>>();
        }
    }
}
