using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaInterRelatedActivityService : IGenericQueryService<BcmBiaInterRelatedActivityDto, BcmBiaInterRelatedActivity>, IGenericWriteService<BcmBiaInterRelatedActivityAddDto, BcmBiaInterRelatedActivityEditDto> //BiaInterRelatedActivity 
    {
    }

}
