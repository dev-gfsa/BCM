using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtCheckListItemService : IGenericQueryService<BcmEtCheckListItemDto, BcmEtCheckListItem>, IGenericWriteService<BcmEtCheckListItemAddDto, BcmEtCheckListItemEditDto>
    {

    }

}
