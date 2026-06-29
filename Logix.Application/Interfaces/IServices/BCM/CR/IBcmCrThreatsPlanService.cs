using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrThreatsPlanService : IGenericQueryService<BcmCrThreatsPlanDto, BcmCrThreatsPlansVw>, IGenericWriteService<BcmCrThreatsPlanAddDto, BcmCrThreatsPlanEditDto> //BcmCrThreatsPlan 
    {

    }
}
