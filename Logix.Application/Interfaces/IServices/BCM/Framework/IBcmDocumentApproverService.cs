using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmDocumentApproverService : IGenericQueryService<BcmDocumentApproverDto, BcmDocumentApprover>, IGenericWriteService<BcmDocumentApproverAddDto, BcmDocumentApproverEditDto> //DocumentApprover 
    {
    }

}
