using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaImpactCriteriaService : IGenericQueryService<BcmBiaImpactCriteriaDto, BcmBiaImpactCriteria>, IGenericWriteService<BcmBiaImpactCriteriaAddDto, BcmBiaImpactCriteriaEditDto> //BiaImpactCriteria 
    {
    }

}
