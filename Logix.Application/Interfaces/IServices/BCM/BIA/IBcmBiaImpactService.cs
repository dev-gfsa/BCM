using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaImpactService : IGenericQueryService<BcmBiaImpactDto, BcmBiaImpact>, IGenericWriteService<BcmBiaImpactAddDto, BcmBiaImpactEditDto> //BiaImpact 
    {
        Task<IResult<string>> UpdateDisruptionImpact(List<DisruptionImpact> entity, CancellationToken cancellationToken = default);

    }

}
