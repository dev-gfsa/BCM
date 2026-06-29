using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories
{
    public class QueryBCMRepository<T> : IQueryBCMRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;

        public QueryBCMRepository(ApplicationDbContext context)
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
