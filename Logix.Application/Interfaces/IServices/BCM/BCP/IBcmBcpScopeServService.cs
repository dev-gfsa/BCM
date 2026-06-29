using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpScopeServService : IGenericQueryService<BcmBcpScopeServDto, BcmBcpScopeServVw>, IGenericWriteService<BcmBcpScopeServDto, BcmBcpScopeServEditDto> //BcmBpScopeService 
    {
    }

}
