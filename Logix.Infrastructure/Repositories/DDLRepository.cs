using System.Linq.Expressions;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories
{
    public class DDLRepository : IDDLRepository
    {
        private readonly ApplicationDbContext context;

        public DDLRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<DDLItem<TValue>>> GetDDL<T, TValue>(Expression<Func<T, bool>> where, Expression<Func<T, string>> nameSelector, Expression<Func<T, TValue>> valueSelector) where T : class
        {
            var entities = context.Set<T>().AsNoTracking().Where(where);//.ToListAsync();
            return await entities.Select(entity => new DDLItem<TValue>
            {
                Name = nameSelector.Compile()(entity),
                Value = valueSelector.Compile()(entity)
            }).ToListAsync();
        }
    }
}
