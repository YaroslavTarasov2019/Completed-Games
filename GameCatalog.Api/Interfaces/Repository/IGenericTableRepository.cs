using Microsoft.AspNetCore.Mvc;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IGenericTableRepository
    {
        List<IDictionary<string, object>> GetTable<TEntity>() where TEntity : class;
    }
}
