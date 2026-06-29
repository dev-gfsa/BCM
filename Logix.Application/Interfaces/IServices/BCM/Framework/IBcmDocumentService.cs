using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmDocumentService : IGenericQueryService<BcmDocumentDto, BcmDocument>, IGenericWriteService<BcmDocumentAddDto, BcmDocumentEditDto> //Document 
    {
    }

}
