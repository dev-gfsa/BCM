using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Application.Interfaces.IServices.BCM.Pro
{
    public interface IBcmProActivityService : IGenericQueryService<BcmProActivityDto, BcmProActivity>, IGenericWriteService<BcmProActivityAddDto, BcmProActivityEditDto> //Activity 
    {
    }

}
