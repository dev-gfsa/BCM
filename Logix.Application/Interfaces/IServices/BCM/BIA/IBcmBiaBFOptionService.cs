using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaBFOptionService : IGenericQueryService<BcmBiaBFOptionDto, BcmBiaBFOption>, IGenericWriteService<BcmBiaBFOptionAddDto, BcmBiaBFOptionEditDto> //BiaBFOption 
    {
    }

}
