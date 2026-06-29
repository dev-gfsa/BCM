using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskIndividualOwnerService : IGenericQueryService<BcmRiskIndividualOwnerDto, BcmRiskIndividualOwnerVw>, IGenericWriteService<BcmRiskIndividualOwnerDto, BcmRiskIndividualOwnerEditDto>
    {
    }
}
