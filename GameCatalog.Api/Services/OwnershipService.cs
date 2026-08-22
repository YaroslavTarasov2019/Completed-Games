using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Server.Model;

namespace GameCatalog.Api.Services
{
    public class OwnershipService : IOwnershipService
    {
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IAdd_To_DataBase _add_to_database;

        public OwnershipService(IGet_List_Repository get_List_Repository, IAdd_To_DataBase add_to_database)
        {
            _get_List_Repository = get_List_Repository;
            _add_to_database = add_to_database;
        }

        public IEnumerable<IDictionary<string, object>> GetTableDataByNameOwn()
        {
            return _get_List_Repository.Ownership_ModelRet();
        }

        public void AddPurchaseService(MyModel2 data)
        {
            int operationId = _add_to_database.Add_To_own_With_return(data.Name, data.Shop, data.Price, data.Date, data.Player, data.Currency.ToString());

            if (data.ListOfGames.Length >= 2)
            {
                foreach (var game in data.ListOfGames)
                {
                    _add_to_database.Add_To(new TableRow { Table= "ownListGame", Value1= game.ToString(), Value2= 20.ToString(), Value3= operationId.ToString(), Value4= null, Value5= null, Value6= null } );
                }
            }
            else if (data.ListOfGames.Length == 1)
            {
                _add_to_database.Add_To(new TableRow { Table= "ownListGame", Value1= data.ListOfGames[0].ToString(), Value2= 19.ToString(), Value3= operationId.ToString(), Value4= null, Value5= null, Value6= null } );
            }
            else
            {

            }
        }

        public void AttachPurchaseToGame(MyModel3 data)
        {
            if (data.ListOfGames.Length >= 2)
            {
                foreach (var game in data.ListOfGames)
                {
                    _add_to_database.Add_To(new TableRow { Table= "ownListGame", Value1= game.ToString(), Value2= data.Type.ToString(), Value3= data.Own[0].ToString(), Value4= null, Value5= null, Value6= null });
                }
            }
            else if (data.ListOfGames.Length == 1)
            {
                _add_to_database.Add_To(new TableRow { Table= "ownListGame", Value1= data.ListOfGames[0].ToString(), Value2= data.Type.ToString(), Value3= data.Own[0].ToString(), Value4= null, Value5= null, Value6= null });
            }
            else
            {

            }
        }
    }
}
