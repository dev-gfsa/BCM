using System.Linq.Expressions;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> Entities { get; }
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAll(int skip, int take);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, int skip, int take);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, int skip, int take);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, bool>> expression, Expression<Func<T, R>> selector);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression, int skip, int take);
        Task<T?> GetOne(Expression<Func<T, bool>> expression);
        Task<R?> GetOne<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression);
        Task Add(T entity);
        Task<T> AddAndReturn(T entity);
        void Remove(T entitiy);
        void Update(T entitiy);
        void UpdateAll(IEnumerable<T> entities);
        Task<T?> GetById(int Id);
        Task<T?> GetById(long Id);
        Task<IEnumerable<T>> Addlist(IEnumerable<T> entities);
    }

}
