using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpVendorService : IGenericQueryService<BcmItdrpVendorDto, BcmItdrVendorsVw>, IGenericWriteService<BcmItdrpVendorDto, BcmItdrpVendorEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
