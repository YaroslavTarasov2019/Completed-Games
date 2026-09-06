using GameCatalog.Api.Contexts;
using GameCatalog.Api.Interfaces.Repository;

namespace GameCatalog.Api.Repository;

public class GenericTableRepository(DBContext context) : IGenericTableRepository
{
    public List<IDictionary<string, object>> GetTable<TEntity>() where TEntity : class
    {
        return context.Set<TEntity>()
            .AsEnumerable()
            .Select(e => e.GetType()
                .GetProperties()
                .ToDictionary(
                    prop => prop.Name,
                    prop => prop.GetValue(e) ?? ""
                ))
            .Cast<IDictionary<string, object>>()
            .ToList();
    }
}
