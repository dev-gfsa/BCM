using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaLocationDependencyService : IGenericQueryService<BcmBiaLocationDependencyDto, BcmBiaLocationDependency>, IGenericWriteService<BcmBiaLocationDependencyAddDto, BcmBiaLocationDependencyEditDto> //BiaLocationDependency 
    {
    }

}
