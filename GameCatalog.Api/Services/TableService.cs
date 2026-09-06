using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Services;

public class TableService(IAdd_To_DataBase add_To_DataBase, IGet_One_Repository get_One_Repository, IGet_List_Repository get_List_Repository, IGenericTableRepository genericTableRepository, IGameCacheService gameCacheService) : ITableService
{
    private async void AddListGame(TableRow data)
    {
        add_To_DataBase.Add_To(new TableRow { Table = data.Table, Value1 = data.Value1, Value2 = data.Value2, Value3 = data.Value3, Value4 = null, Value5 = null, Value6 = null });
        await gameCacheService.InvalidateAsync();
    }

    private static int ToInt(string s) => int.TryParse(s, out var i) ? i : 0;

    public void AddRowDB(TableRow data)
    {
        Dictionary<string, Action<TableRow>> _addActions = new Dictionary<string, Action<TableRow>>(StringComparer.OrdinalIgnoreCase)
        {
            ["listgame"] = AddListGame,
            ["country"] = m => add_To_DataBase.Add_To(data),
            ["developerandpublisher"] = m => add_To_DataBase.Add_To(data),
            ["dlc"] = m => add_To_DataBase.Add_To(data),
            ["gameplatform"] = m => add_To_DataBase.Add_To(data),
            ["own"] = m => add_To_DataBase.Add_To(data),
            ["ownListGame"] = m => add_To_DataBase.Add_To(data),
            ["platform"] = m => add_To_DataBase.Add_To(data),
            ["setting"] = m => add_To_DataBase.Add_To(data),
            ["comment"] = m => add_To_DataBase.Add_To(data),
            ["language"] = m => add_To_DataBase.Add_To(data),
            ["company"] = m => add_To_DataBase.Add_To(data),
            ["gamelanguage"] = m => add_To_DataBase.Add_To(data),
            ["grade"] = m => add_To_DataBase.Add_To(data),
            ["countWalktrough"] = m => add_To_DataBase.Add_To(data),
            ["serie"] = m => add_To_DataBase.Add_To(data),
            ["importantWord"] = m => add_To_DataBase.Add_To(data),
            ["achievement"] = m => add_To_DataBase.Add_To(data),
        };

        if (_addActions.TryGetValue(data.Table.ToString(), out var action))
            action(data);    
    }

    public IEnumerable<IDictionary<string, object>> GetTableDataByName(string submitButton)
    {
        var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["listgame"] = genericTableRepository.GetTable<Game>,
            ["country"] = genericTableRepository.GetTable<Country>,
            ["developerandpublisher"] = genericTableRepository.GetTable<DeveloperAndPublisher>,
            ["dlc"] = genericTableRepository.GetTable<DLC>,
            ["gameplatform"] = genericTableRepository.GetTable<GamePlatform>,
            ["own"] = genericTableRepository.GetTable<Own>,
            ["ownListGame"] = genericTableRepository.GetTable<OwnListGame>,
            ["platform"] = genericTableRepository.GetTable<Platform>,
            ["setting"] = genericTableRepository.GetTable<Setting>,
            ["comment"] = genericTableRepository.GetTable<Comment>,
            ["company"] = genericTableRepository.GetTable<Company>,
            ["language"] = genericTableRepository.GetTable<Language>,
            ["gamelanguage"] = genericTableRepository.GetTable<GameLanguage>,
            ["grade"] = genericTableRepository.GetTable<Grade>,
            ["countWalktrough"] = genericTableRepository.GetTable<CountWalkthrough>,
            ["countPlayer"] = genericTableRepository.GetTable<CountPlayer>,
            ["serie"] = genericTableRepository.GetTable<Serie>,
            ["importantWord"] = genericTableRepository.GetTable<ImportantWord>,
            ["achievement"] = genericTableRepository.GetTable<Achievement>,
            ["wishlist"] = genericTableRepository.GetTable<WishList>
        };

        return actions.TryGetValue(submitButton, out var func)
            ? func()
            : Enumerable.Empty<IDictionary<string, object>>();
    }

    public IEnumerable<IDictionary<string, object>> GetTableDataByNameCropped(string submitButton)
    {
        var actions = new Dictionary<string, Func<IEnumerable<IDictionary<string, object>>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["listgame"] = get_List_Repository.Game_ModelRetCropped,
            ["own"] = get_List_Repository.Own_ModelRetCropped
        };

        return actions.TryGetValue(submitButton, out var func)
            ? func()
            : Enumerable.Empty<IDictionary<string, object>>();
    }
}
