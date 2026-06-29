using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpResourcesRequiredService : IGenericQueryService<BcmFrpResourcesRequiredDto, BcmFrpResourcesRequiredVw>, IGenericWriteService<BcmFrpResourcesRequiredDto, BcmFrpResourcesRequiredEditDto> //BcmFrpResourcesRequired 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
