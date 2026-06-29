using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationContactService : IGenericQueryService<BcmApplicationContactDto, BcmApplicationContact>, IGenericWriteService<BcmApplicationContactAddDto, BcmApplicationContactEditDto> //Application 
    {
    }

}
