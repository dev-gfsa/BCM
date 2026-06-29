using System.Linq.Expressions;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IQueryRepository<T> where T : class
    {
        IQueryable<T> Entities { get; }
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAll(int skip, int take);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string[] includes);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include, string include1, string include2, string include3);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, string include, int skip, int take);
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression, int skip, int take);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, int skip, int take);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression);
        Task<IEnumerable<R>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression, int skip, int take);
        Task<IEnumerable<R>> GetAllFrom<R>() where R : class;
        Task<IEnumerable<R>> GetAllFrom<R>(Expression<Func<R, bool>> expression) where R : class;
        Task<T?> GetOne(Expression<Func<T, bool>> expression);
        Task<T?> GetOne(Expression<Func<T, bool>> expression, string include);
        Task<T?> GetOne(Expression<Func<T, bool>> expression, string[] includes);
        Task<R?> GetOne<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression);

        Task<VW?> GetOneFrom<VW>(Expression<Func<VW, bool>> expression) where VW : class;
        Task<T?> GetById(long Id);
        Task<T?> GetById(int Id);
    }
}
