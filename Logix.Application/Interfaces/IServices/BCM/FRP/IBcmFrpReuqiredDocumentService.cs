using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpReuqiredDocumentService : IGenericQueryService<BcmFrpReuqiredDocumentDto, BcmFrpReuqiredDocumentsVw>, IGenericWriteService<BcmFrpReuqiredDocumentDto, BcmFrpReuqiredDocumentEditDto> //BcmFrpReuqiredDocument 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
