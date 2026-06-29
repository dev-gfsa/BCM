
using System.Linq.Expressions;
using Logix.Application.Wrapper;

namespace Logix.Application.Interfaces.IServices
{
    public interface IGenericQueryService<TDto> where TDto : class
    {
        Task<IResult<IEnumerable<TDto>>> GetAll(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, string include1, string include2, string include3, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, string include, int skip, int take, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, int skip, int take, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default);

        Task<IResult<TDto>> GetById(int Id, CancellationToken cancellationToken = default);
        Task<IResult<TDto>> GetById(long Id, CancellationToken cancellationToken = default);
        Task<IResult<TEditDto>> GetForUpdate<TEditDto>(int Id, CancellationToken cancellationToken = default);
        Task<IResult<TEditDto>> GetForUpdate<TEditDto>(long Id, CancellationToken cancellationToken = default);
        Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default);
        Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, string include, CancellationToken cancellationToken = default);
        Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, string[] includes, CancellationToken cancellationToken = default);
        Task<IResult<R>> GetOne<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default);

    }

    public interface IGenericQueryService<TDto, TView> : IGenericQueryService<TDto> where TDto : class where TView : class
    {
        Task<IResult<IEnumerable<TView>>> GetAllVW(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<TView>>> GetAllVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default);
        Task<IResult<TView>> GetOneVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default);
    }
}