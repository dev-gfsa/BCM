using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpPeriodicRecoverTestsTypeService : IGenericQueryService<BcmItdrpPeriodicRecoverTestsTypeDto, BcmItdrpPeriodicRecoverTestsType>, IGenericWriteService<BcmItdrpPeriodicRecoverTestsTypeDto, BcmItdrpPeriodicRecoverTestsTypeEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
