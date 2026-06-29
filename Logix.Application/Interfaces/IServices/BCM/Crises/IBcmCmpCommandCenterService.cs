using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpCommandCenterService : IGenericQueryService<BcmCmpCommandCenterDto, BcmCmpCommandCenterVw>, IGenericWriteService<BcmCmpCommandCenterAddDto, BcmCmpCommandCenterEditDto>
    {
        public Task<List<CommandCenter>> GetCommandCenter(long planId, CancellationToken cancellationToken = default);
    }
}
