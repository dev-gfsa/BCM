using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpRelatedDocumentService : IGenericQueryService<BcmItdrpRelatedDocumentDto, BcmItdrDocumentsVw>, IGenericWriteService<BcmItdrpRelatedDocumentDto, BcmItdrpRelatedDocumentEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
