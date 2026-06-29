using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaCompletionHistoryService : IGenericQueryService<BcmBiaCompletionHistoryDto, BcmBiaCompletionHistory>, IGenericWriteService<BcmBiaCompletionHistoryAddDto, BcmBiaCompletionHistoryEditDto> //BiaCompletionHistory 
    {
    }

}
