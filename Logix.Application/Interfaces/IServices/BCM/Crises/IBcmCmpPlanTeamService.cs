using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpPlanTeamService : IGenericQueryService<BcmCmpPlanTeamDto, BcmCmpPlanTeamVw>, IGenericWriteService<BcmCmpPlanTeamAddDto, BcmCmpPlanTeamEditDto>
    {

    }
}
