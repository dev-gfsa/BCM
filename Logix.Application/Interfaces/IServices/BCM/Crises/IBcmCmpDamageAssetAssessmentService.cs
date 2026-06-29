using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpDamageAssetAssessmentService : IGenericQueryService<BcmCmpDamageAssetAssessmentDto, BcmCmpDamageAssetAssessmentVw>, IGenericWriteService<BcmCmpDamageAssetAssessmentAddDto, BcmCmpDamageAssetAssessmentEditDto>
    {

        Task<IResult<BcmCmpDamageAssetAssessmentDto>> AddAddDamageAssetAssessmen(BcmCmpDamageAssetAssessmentAddDto entity, CancellationToken cancellationToken = default);

        Task<IResult<BcmCmpDamageAssetAssessmentEditDto>> UpdateDamagAssessmen(BcmCmpDamageAssetAssessmentEditDto entity, CancellationToken cancellationToken = default);
    }
}
