using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaProcessDependencyService : IGenericQueryService<BcmBiaProcessDependencyDto, BcmBiaProcessDependency>, IGenericWriteService<BcmBiaProcessDependencyAddDto, BcmBiaProcessDependencyEditDto> //BiaProcessDependency 
    {
    }

}
