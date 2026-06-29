using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpResourceService : IGenericQueryService<BcmFrpResourceDto, BcmFrpResource>, IGenericWriteService<BcmFrpResourceDto, BcmFrpResourceEditDto> //BcmFrpResource 
    {

    }
}
