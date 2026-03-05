using SiteServer.Interfaces.Repository;
using SiteServer.Interfaces.Services;
using SiteServer.Server.Model;

namespace SiteServer.Services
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
                    _add_to_database.Add_To_ownListGame(game, "A PART OF", operationId);
                }
            }
            else if (data.ListOfGames.Length == 1)
            {
                _add_to_database.Add_To_ownListGame(data.ListOfGames[0], "IS", operationId);
            }
            else
            {

            }
        }
    }
}
