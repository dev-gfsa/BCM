using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmDocumentAuthorService : IGenericQueryService<BcmDocumentAuthorDto, BcmDocumentAuthor>, IGenericWriteService<BcmDocumentAuthorAddDto, BcmDocumentAuthorEditDto> //DocumentAuthor 
    {
    }

}
