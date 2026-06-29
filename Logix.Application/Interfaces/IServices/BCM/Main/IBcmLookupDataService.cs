using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmLookupDataService : IGenericQueryService<BcmLookupDataDto, BcmLookupData>, IGenericWriteService<BcmLookupDataAddDto, BcmLookupDataEditDto> //LookupData 
    {
    }

}
