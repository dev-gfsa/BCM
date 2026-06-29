using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaBFOptionDetailService : IGenericQueryService<BcmBiaBFOptionDetailDto, BcmBiaBFOptionDetail>, IGenericWriteService<BcmBiaBFOptionDetailAddDto, BcmBiaBFOptionDetailEditDto> //BiaBFOptionDetail 
    {
    }

}
