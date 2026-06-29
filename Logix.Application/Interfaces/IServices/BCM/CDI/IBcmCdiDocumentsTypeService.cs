
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI
{
    public interface IBcmCdiDocumentsTypeService : IGenericQueryService<BcmCdiDocumentsTypeDto, BcmCdiDocumentsType>, IGenericWriteService<BcmCdiDocumentsTypeAddDto, BcmCdiDocumentsTypeEditDto> //BcmCdiDocumentsType 
    {

    }
}
