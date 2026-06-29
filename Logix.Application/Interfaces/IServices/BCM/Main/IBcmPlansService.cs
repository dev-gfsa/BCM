using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmPlansService : IGenericQueryService<BcmPlansDto, BcmPlansVw>, IGenericWriteService<BcmPlansDto, BcmPlansEditDto> //Contact 
    {
    }

}
