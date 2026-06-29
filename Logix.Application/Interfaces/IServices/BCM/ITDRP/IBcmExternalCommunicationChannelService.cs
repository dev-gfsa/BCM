using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmExternalCommunicationChannelService : IGenericQueryService<BcmExternalCommunicationChannelDto, BcmExternalCommunicationChannel>, IGenericWriteService<BcmExternalCommunicationChannelDto, BcmExternalCommunicationChannelEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
