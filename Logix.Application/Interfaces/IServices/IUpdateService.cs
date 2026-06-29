using Logix.Application.Wrapper;

namespace Logix.Application.Interfaces.IServices
{
    public interface IUpdateService<R> where R : class
    {
        Task<IResult<R>> Update(R entity, CancellationToken cancellationToken = default);
        Task<IResult<R>> GetForUpdate(long Id, CancellationToken cancellationToken = default);
    }
}
