using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationProActivityService : IGenericQueryService<BcmApplicationProActivityDto, BcmApplicationProActivity>, IGenericWriteService<BcmApplicationProActivityAddDto, BcmApplicationProActivityEditDto> //Application 
    {
    }

}
