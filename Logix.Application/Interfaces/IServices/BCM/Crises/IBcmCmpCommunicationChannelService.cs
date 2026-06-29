using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpCommunicationChannelService : IGenericQueryService<BcmCmpCommunicationChannelDto, BcmCmpCommunicationChannelsVw>, IGenericWriteService<BcmCmpCommunicationChannelAddDto, BcmCmpCommunicationChannelEditDto>
    {
        public Task<List<CommunicationChannel>> GetCommunicationChannel(long Id,CancellationToken cancellationToken=default);
    }
}
