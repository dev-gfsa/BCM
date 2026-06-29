using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpScopeAppService : IGenericQueryService<BcmBcpScopeAppDto, BcmBcpScopeAppVw>, IGenericWriteService<BcmBcpScopeAppDto, BcmBcpScopeAppEditDto> //BcmBcpScopeApp 
    {
    }

}
