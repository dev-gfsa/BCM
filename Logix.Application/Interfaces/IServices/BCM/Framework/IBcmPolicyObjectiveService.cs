using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmPolicyObjectiveService : IGenericQueryService<BcmPolicyObjectiveDto, BcmPolicyObjective>, IGenericWriteService<BcmPolicyObjectiveAddDto, BcmPolicyObjectiveEditDto> //PolicyObjective 
    {
    }

}
