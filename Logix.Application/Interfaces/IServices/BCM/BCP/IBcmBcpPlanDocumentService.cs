using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanDocumentService : IGenericQueryService<BcmBcpPlanDocumentDto, BcmBcpPlanDocument>, IGenericWriteService<BcmBcpPlanDocumentAddDto, BcmBcpPlanDocumentEditDto> //BcpPlanDocument 
    {
    }

}
