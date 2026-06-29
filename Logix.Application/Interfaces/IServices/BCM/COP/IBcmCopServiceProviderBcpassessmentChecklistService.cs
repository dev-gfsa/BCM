using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopServiceProviderBcpassessmentChecklistService : IGenericQueryService<BcmCopServiceProviderBcpassessmentChecklistDto, BcmCopServiceProviderBcpassessmentChecklist>, IGenericWriteService<BcmCopServiceProviderBcpassessmentChecklistDto, BcmCopServiceProviderBcpassessmentChecklistEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
