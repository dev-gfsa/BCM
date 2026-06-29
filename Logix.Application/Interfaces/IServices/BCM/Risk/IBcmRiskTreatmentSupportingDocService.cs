using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskTreatmentSupportingDocService : IGenericQueryService<BcmRiskTreatmentSupportingDocDto, BcmRiskTreatmentSupportingDocsVw>, IGenericWriteService<BcmRiskTreatmentSupportingDocDto, BcmRiskTreatmentSupportingDocEditDto>
    {
    }
}
