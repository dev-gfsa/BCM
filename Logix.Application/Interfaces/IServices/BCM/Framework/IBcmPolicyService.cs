using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmPolicyService : IGenericQueryService<BcmPolicyDto, BcmPolicy>, IGenericWriteService<BcmPolicyAddDto, BcmPolicyEditDto> //Policy 
    {
    }

}
