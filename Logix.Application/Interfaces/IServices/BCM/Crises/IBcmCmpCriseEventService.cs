using Logix.Application.DTOs.BCM.Crises;

using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpCriseEventService : IGenericQueryService<BcmCmpCriseEventDto, BcmCmpCriseEventVw>, IGenericWriteService<BcmCmpCriseEventAddDto, BcmCmpCriseEventEditDto>
    {
        Task<IResult<IEnumerable<BcmCmpClassification>>> BcmCmpClassificationCharts(CancellationToken cancellationToken = default);

        Task<IResult<IEnumerable<CrisesStateLookup>>> CrisesStateCharts(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<ImpactMatrices>>> CrisesImpactMatricesVwCharts(CancellationToken cancellationToken = default);
    }
}
