using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmContactService : IGenericQueryService<BcmContactDto, BcmContact>, IGenericWriteService<BcmContactAddDto, BcmContactEditDto> //Contact 
    {
    }

}
