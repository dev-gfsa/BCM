using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpRelatedFunctionService : IGenericQueryService<BcmFrpRelatedFunctionDto, BcmFrpRelatedFunctionsVw>, IGenericWriteService<BcmFrpRelatedFunctionAddDto, BcmFrpRelatedFunctionEditDto> //BcmFrpRelatedFunction 
    {

    }
}
