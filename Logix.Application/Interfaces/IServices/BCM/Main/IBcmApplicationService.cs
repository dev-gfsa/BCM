using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationService : IGenericQueryService<BcmApplicationDto, BcmApplication>, IGenericWriteService<BcmApplicationAddDto, BcmApplicationEditDto> //Application 
    {
    }

}
