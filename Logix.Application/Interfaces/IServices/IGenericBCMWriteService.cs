using Logix.Application.Wrapper;

namespace Logix.Application.Interfaces.IServices
{
    public interface IGenericBCMWriteService<TAddDto, TUpdateDto> where TAddDto : class where TUpdateDto : class
    {
        Task<IResult<TAddDto>> Add(TAddDto entity, CancellationToken cancellationToken = default);
        Task<IResult<TUpdateDto>> Update(TUpdateDto entity, CancellationToken cancellationToken = default);
        Task<IResult> Remove(long Id, CancellationToken cancellationToken = default);
        Task<IResult> Remove(int Id, CancellationToken cancellationToken = default);

    }
}
