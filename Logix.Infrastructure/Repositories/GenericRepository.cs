using System.Linq.Expressions;
using Logix.Application.Interfaces.IRepositories;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        //replace DbContex with ApplicationDbContext
        private ApplicationDbContext _context;


        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;

        }

        public virtual IQueryable<T> Entities => _context.Set<T>().AsNoTracking();

        public virtual async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }


        public virtual async Task<IEnumerable<T>> GetAll(int skip, int take)
        {
            return await _context.Set<T>().Skip(skip).Take(take).ToListAsync();
        }


        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().Where(expression).AsNoTracking().ToListAsync();
        }


        public virtual async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, int skip, int take)
        {
            return await _context.Set<T>().Where(expression).Skip(skip).Take(take).ToListAsync();
        }


        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector)
        {
            return await _context.Set<T>().Select(selector).ToListAsync();
        }

        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, int skip, int take)
        {
            return await _context.Set<T>().Select(selector).Skip(skip).Take(take).ToListAsync();
        }


        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().Where(expression).Select(selector).ToListAsync();
        }

        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, bool>> expression, Expression<Func<T, R>> selector)
        {
            return await _context.Set<T>().Where(expression).Select(selector).ToListAsync();
        }

        public virtual async Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression, int skip, int take)
        {
            return await _context.Set<T>().Where(expression).Select(selector).Skip(skip).Take(take).ToListAsync();
        }

        public async Task<T?> GetOne(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().SingleOrDefaultAsync(expression);
        }

        public async Task<R?> GetOne<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().Where(expression).Select(selector).SingleOrDefaultAsync();
        }

        public async Task<T?> GetById(int Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }


        public async Task<T?> GetById(long Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }


        public virtual async Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task<T> AddAndReturn(T entity)
        {
            var result = await _context.Set<T>().AddAsync(entity);

            return result.Entity;
        }

        public async Task<IEnumerable<T>> Addlist(IEnumerable<T> entities)
        {
            await _context.AddRangeAsync(entities);
            return entities;
        }

        public virtual void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public void UpdateAll(IEnumerable<T> entities)
        {
            _context.UpdateRange(entities);

        }

        public virtual void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);

        }

    }
}
