using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpScenarioActivityService : IGenericQueryService<BcmFrpScenarioActivityDto, BcmFrpScenarioActivitiesVw>, IGenericWriteService<BcmFrpScenarioActivityDto, BcmFrpScenarioActivityEditDto> //BcmFrpScenarioActivity 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
