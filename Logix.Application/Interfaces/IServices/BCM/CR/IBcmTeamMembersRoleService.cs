using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmTeamMembersRoleService : IGenericQueryService<BcmTeamMembersRoleDto, BcmTeamMembersRole>, IGenericWriteService<BcmTeamMembersRoleAddDto, BcmTeamMembersRoleEditDto> //BcmTeamMembersRole 
    {

    }
}
