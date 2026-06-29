using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmRequestResourceRequirementService : IGenericQueryService<BcmCmRequestResourceRequirementDto, BcmCmRequestResourceRequirementVw>, IGenericWriteService<BcmCmRequestResourceRequirementAddDto, BcmCmRequestResourceRequirementEditDto>
    {
      
    }
}
