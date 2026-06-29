

using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP
{
    public interface IBcmFrpRecoveryLocationService : IGenericQueryService<BcmFrpRecoveryLocationDto, BcmFrpRecoveryLocationsVw>, IGenericWriteService<BcmFrpRecoveryLocationDto, BcmFrpRecoveryLocationEditDto> //BcmFrpRecoveryLocation 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
