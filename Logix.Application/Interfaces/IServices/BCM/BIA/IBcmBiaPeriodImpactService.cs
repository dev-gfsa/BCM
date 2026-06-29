using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaPeriodImpactService : IGenericQueryService<BcmBiaPeriodImpactDto, BcmBiaPeriodImpact>, IGenericWriteService<BcmBiaPeriodImpactAddDto, BcmBiaPeriodImpactEditDto> //BiaPeriodImpact 
    {
    }

}
