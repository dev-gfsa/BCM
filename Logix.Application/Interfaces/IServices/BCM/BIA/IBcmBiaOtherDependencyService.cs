using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaOtherDependencyService : IGenericQueryService<BcmBiaOtherDependencyDto, BcmBiaOtherDependency>, IGenericWriteService<BcmBiaOtherDependencyAddDto, BcmBiaOtherDependencyEditDto> //BiaOtherDependency 
    {
    }

}
