using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRoleService : IGenericQueryService<BcmBcpRoleDto, BcmBcpRole>, IGenericWriteService<BcmBcpRoleAddDto, BcmBcpRoleEditDto> //BcpRole 
    {
    }

}
