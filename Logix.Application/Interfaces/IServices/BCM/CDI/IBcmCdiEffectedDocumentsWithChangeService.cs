using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI
{

    public interface IBcmCdiEffectedDocumentsWithChangeService : IGenericQueryService<BcmCdiEffectedDocumentsWithChangeDto, BcmCdiEffectedDocumentsWithChangeVw>, IGenericWriteService<BcmCdiEffectedDocumentsWithChangeAddDto, BcmCdiEffectedDocumentsWithChangeEditDto> //BcmCdiEffectedDocumentsWithChange 
    {

    }
}
