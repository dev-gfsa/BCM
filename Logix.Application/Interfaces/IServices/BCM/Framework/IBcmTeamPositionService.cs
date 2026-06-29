using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmTeamPositionService : IGenericQueryService<BcmTeamPositionDto, BcmTeamPosition>, IGenericWriteService<BcmTeamPositionAddDto, BcmTeamPositionEditDto> //TeamPosition 
    {
    }

}
