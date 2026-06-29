using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Application.Interfaces.IServices.BCM.Pro
{
    public interface IBcmProActivityPersonsInvolveService : IGenericQueryService<BcmProActivityPersonsInvolveDto, BcmProActivityPersonsInvolve>, IGenericWriteService<BcmProActivityPersonsInvolveAddDto, BcmProActivityPersonsInvolveEditDto> //ProActivityPersonsInvolve 
    {
    }

}
