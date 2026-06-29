using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpSupportingDocumentService : IGenericQueryService<BcmBcpSupportingDocumentDto, BcmBcpSupportingDocumentsVw>, IGenericWriteService<BcmBcpSupportingDocumentAddDto, BcmBcpSupportingDocumentEditDto> //BcpSupportingDocument 
    {
    }

}
