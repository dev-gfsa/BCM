using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmReturnChecklistService : IGenericQueryService<BcmReturnChecklistDto, BcmReturnChecklist>, IGenericWriteService<BcmReturnChecklistAddDto, BcmReturnChecklistEditDto> //ReturnChecklist 
    {
    }

}
