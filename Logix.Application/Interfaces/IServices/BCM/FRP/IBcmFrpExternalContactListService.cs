using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpExternalContactListService : IGenericQueryService<BcmFrpExternalContactListDto, BcmFrpExternalContactListVw>, IGenericWriteService<BcmFrpExternalContactListDto, BcmFrpExternalContactListEditDto> //BcmFrpExternalContactList 
    {

    }
}
