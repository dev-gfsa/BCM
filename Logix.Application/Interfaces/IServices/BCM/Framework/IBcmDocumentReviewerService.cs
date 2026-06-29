using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmDocumentReviewerService : IGenericQueryService<BcmDocumentReviewerDto, BcmDocumentReviewer>, IGenericWriteService<BcmDocumentReviewerAddDto, BcmDocumentReviewerEditDto> //DocumentReviewer 
    {
    }

}
