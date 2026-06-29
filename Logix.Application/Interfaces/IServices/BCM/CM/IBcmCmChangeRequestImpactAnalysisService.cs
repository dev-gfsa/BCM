using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmChangeRequestImpactAnalysisService : IGenericQueryService<BcmCmChangeRequestImpactAnalysisDto, BcmCmChangeRequestImpactAnalysisVw>, IGenericWriteService<BcmCmChangeRequestImpactAnalysisAddDto, BcmCmChangeRequestImpactAnalysisEditDto>
    {
    }
}
