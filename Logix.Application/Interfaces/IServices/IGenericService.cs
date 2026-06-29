using System.Linq.Expressions;
using Logix.Application.Wrapper;

namespace Logix.Application.Interfaces.IServices
{
    public interface IGenericService<T> where T : class
    {
        Task<IResult<IEnumerable<T>>> GetAll(CancellationToken cancellationToken = default);

        Task<IResult<IEnumerable<T>>> GetAll(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
        //Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<T, R>> selector, CancellationToken cancellationToken = default);
        // Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<T, R>> selector, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
        // Task<IResult<T>> GetOne(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
        Task<IResult<T>> GetById(int Id, CancellationToken cancellationToken = default);
        Task<IResult<T>> GetById(long Id, CancellationToken cancellationToken = default);
        Task<IResult<DtResult<T>>> GetAll(DtRequest dtRequest, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

        Task<IResult<DtResult<T>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default);


        Task<IResult<T>> Add(T entity, CancellationToken cancellationToken = default);




        Task<IResult> Remove(int Id, CancellationToken cancellationToken = default);
        Task<IResult> Remove(long Id, CancellationToken cancellationToken = default);
        Task<IResult<T>> Update(T entity, CancellationToken cancellationToken = default);
        Task<IResult> ChangeActive(T entity, CancellationToken cancellationToken = default);
    }
}
