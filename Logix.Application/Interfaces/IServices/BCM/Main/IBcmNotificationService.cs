using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmNotificationService : IGenericQueryService<BcmNotificationDto, BcmNotification>
    {
        Task<IResult<BcmNotificationAddDto>> Add(BcmNotificationAddDto entity, CancellationToken cancellationToken = default);
        Task<IResult<BcmNotificationDto>> Read(long Id, CancellationToken cancellationToken = default);

        Task<IResult<string>> ReadAll(List<long> Idis, CancellationToken cancellationToken = default);
    }

}
