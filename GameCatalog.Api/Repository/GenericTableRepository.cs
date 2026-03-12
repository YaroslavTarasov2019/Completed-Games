using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Repository
{
    public class GenericTableRepository : IGenericTableRepository
    {
        private readonly DBContext _context;

        public GenericTableRepository(DBContext context)
        {
            _context = context;
        }

        public List<IDictionary<string, object>> GetTable<TEntity>() where TEntity : class
        {
            return _context.Set<TEntity>()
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
}