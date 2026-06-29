using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmPolicyRequirementService : IGenericQueryService<BcmPolicyRequirementDto, BcmPolicyRequirement>, IGenericWriteService<BcmPolicyRequirementAddDto, BcmPolicyRequirementEditDto> //PolicyRequirement 
    {
    }

}
