using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpInternalDependencyService : IGenericQueryService<BcmFrpInternalDependencyDto, BcmFrpInternalDependencyVw>, IGenericWriteService<BcmFrpInternalDependencyDto, BcmFrpInternalDependencyEditDto> //BcmFrpInternalDependency 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
