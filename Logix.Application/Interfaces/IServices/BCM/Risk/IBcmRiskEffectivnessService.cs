using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskEffectivnessService : IGenericQueryService<BcmRiskEffectivnessDto, BcmRiskEffectivness>, IGenericWriteService<BcmRiskEffectivnessDto, BcmRiskEffectivnessEditDto>
    {
    }
}
