using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmLocationService : IGenericQueryService<BcmLocationDto, BcmLocation>, IGenericWriteService<BcmLocationAddDto, BcmLocationEditDto> //BcmLocation 
    {
    }

}
