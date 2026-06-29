using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpInternalContactListService : IGenericQueryService<BcmFrpInternalContactListDto, BcmFrpInternalContactListVw>, IGenericWriteService<BcmFrpInternalContactListDto, BcmFrpInternalContactListEditDto> //BcmFrpFunctionProcess 
    {

    }
}
