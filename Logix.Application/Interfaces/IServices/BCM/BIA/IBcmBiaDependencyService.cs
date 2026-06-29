using System.Linq.Expressions;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaDependencyService : IGenericQueryService<BcmBiaDependencyDto, BcmBiaDependency>, IGenericWriteService<BcmBiaDependencyAddDto, BcmBiaDependencyEditDto> //BiaDependency 
    {
        Task<IResult<IEnumerable<BcmBiaDependencyDto>>> GetAllDependency(long biaId, CancellationToken cancellationToken = default);
    }

}
