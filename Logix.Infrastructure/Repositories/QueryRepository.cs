using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories
{
    public class QueryRepository<T> : IQueryRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;

        public QueryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public virtual IQueryable<T> Entities => _context.Set<T>().AsNoTracking();

        public virtual async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().Where(expression).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include)
        {
            return await _context.Set<T>().Where(expression).Include(include).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include, string include1, string include2, string include3)
        {
            return await _context.Set<T>().Where(expression).Include(include).Include(include1).Include(include2).Include(include3).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, params string[] includes)
        {
            var query = _context.Set<T>().Where(expression);

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include, int skip, int take)
        {
            return await _context.Set<T>().Where(expression).Include(include).Skip(skip).Take(take).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, int skip, int take)
        {
            return await _context.Set<T>().Where(expression).Skip(skip).Take(take).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().Where(expression).AsNoTracking().Select(selector).ToListAsync();
        }

        public async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression, int skip, int take)
        {
            return await _context.Set<T>().Where(expression).Skip(skip).Take(take).AsNoTracking().Select(selector).ToListAsync();
        }
        public virtual async Task<IEnumerable<T>> GetAll(int skip, int take)
        {
            return await _context.Set<T>().Skip(skip).Take(take).ToListAsync();
        }

        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector)
        {
            return await _context.Set<T>().Select(selector).ToListAsync();
        }

        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, int skip, int take)
        {
            return await _context.Set<T>().Select(selector).Skip(skip).Take(take).ToListAsync();
        }

        public async Task<IEnumerable<R>> GetAllFrom<R>() where R : class
        {
            return await _context.Set<R>().AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<R>> GetAllFrom<R>(Expression<Func<R, bool>> expression) where R : class
        {
            return await _context.Set<R>().Where(expression).AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetOne(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(expression);
        }
        public async Task<T?> GetOne(Expression<Func<T, bool>> expression, string include)
        {
            return await _context.Set<T>().Include(include).AsNoTracking().FirstOrDefaultAsync(expression);
        }

        public async Task<T?> GetOne(Expression<Func<T, bool>> expression, params string[] includes)
        {
            var query = _context.Set<T>().AsNoTracking();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(expression);
        }
        public async Task<VW?> GetOneFrom<VW>(Expression<Func<VW, bool>> expression) where VW : class
        {
            return await _context.Set<VW>().AsNoTracking().SingleOrDefaultAsync(expression);
        }

        public async Task<R?> GetOne<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().Where(expression).Select(selector).SingleOrDefaultAsync();
        }


        public async Task<T?> GetById(long Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }
        public async Task<T?> GetById(int Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }
    }
}
