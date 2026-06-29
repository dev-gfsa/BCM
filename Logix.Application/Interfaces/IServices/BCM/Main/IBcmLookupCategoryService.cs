using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmLookupCategoryService : IGenericQueryService<BcmLookupCategoryDto, BcmLookupCategory>, IGenericWriteService<BcmLookupCategoryAddDto, BcmLookupCategoryEditDto> //LookupCategory 
    {
    }

}
