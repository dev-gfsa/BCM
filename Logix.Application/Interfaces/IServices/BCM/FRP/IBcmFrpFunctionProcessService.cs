using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpFunctionProcessService : IGenericQueryService<BcmFrpFunctionProcessDto, BcmFrpFunctionProcessVw>, IGenericWriteService<BcmFrpFunctionProcessAddDto, BcmFrpFunctionProcessEditDto> //BcmFrpFunctionProcess 
    {

    }
}
