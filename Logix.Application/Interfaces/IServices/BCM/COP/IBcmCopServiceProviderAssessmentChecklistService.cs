using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopServiceProviderAssessmentChecklistService : IGenericQueryService<BcmCopServiceProviderAssessmentChecklistDto, BcmCopServiceProviderAssessmentChecklistVw>, IGenericWriteService<BcmCopServiceProviderAssessmentChecklistDto, BcmCopServiceProviderAssessmentChecklistEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
