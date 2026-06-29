using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmChangeExecutionRecordService : IGenericQueryService<BcmCmChangeExecutionRecordDto, BcmCmChangeExecutionRecordVw>, IGenericWriteService<BcmCmChangeExecutionRecordAddDto, BcmCmChangeExecutionRecordEditDto>
    {
    }
}
