using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpExternalDependencyService : IGenericQueryService<BcmFrpExternalDependencyDto, BcmFrpExternalDependencyVw>, IGenericWriteService<BcmFrpExternalDependencyDto, BcmFrpExternalDependencyEditDto> //BcmFrpExternalDependency 
    {
        //  object GetAll(Func<BcmFrpExternalDependencyDto, bool> join, Task<IResult<IEnumerable<BcmFrpExternalDependencyDto>>> task, object on, object ownerId, object equals, object id, object where, object p1, object select, object p2);
    }
}
