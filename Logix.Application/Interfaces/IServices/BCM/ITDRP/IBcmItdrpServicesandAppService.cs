using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpServicesandAppService : IGenericQueryService<BcmItdrpServicesandAppDto, BcmItdrpServicesandApp>, IGenericWriteService<BcmItdrpServicesandAppDto, BcmItdrpServicesandAppEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
