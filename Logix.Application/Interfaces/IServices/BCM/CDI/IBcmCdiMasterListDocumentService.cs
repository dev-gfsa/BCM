using Logix.Application.DTOs.BCM.CDI;

using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI
{
    public interface IBcmCdiMasterListDocumentService : IGenericQueryService<BcmCdiMasterListDocumentDto, BcmCdiMasterListDocumentsVw>, IGenericWriteService<BcmCdiMasterListDocumentAddDto, BcmCdiMasterListDocumentEditDto> //BcmCdiMasterListDocument 
    {

    }
}
