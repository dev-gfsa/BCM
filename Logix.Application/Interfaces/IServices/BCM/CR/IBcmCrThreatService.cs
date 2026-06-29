using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrThreatService : IGenericQueryService<BcmCrThreatDto, BcmCrThreatVw>, IGenericWriteService<BcmCrThreatAddDto, BcmCrThreatEditDto> //BcmCrThreat 
    {
        Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }


}