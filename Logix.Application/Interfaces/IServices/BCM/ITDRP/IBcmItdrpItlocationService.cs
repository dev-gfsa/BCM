using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpItlocationService : IGenericQueryService<BcmItdrpItlocationDto, BcmItdrLocationsVw>, IGenericWriteService<BcmItdrpItlocationDto, BcmItdrpItlocationEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
