using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmTeamService : IGenericQueryService<BcmTeamDto, BcmTeamsVw>, IGenericWriteService<BcmTeamAddDto, BcmTeamEditDto> //Team 
    {

    }

}
