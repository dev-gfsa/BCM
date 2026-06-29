using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMeetingTopicService : IGenericQueryService<BcmCommitteeMeetingTopicDto, BcmCommitteeMeetingTopic>, IGenericWriteService<BcmCommitteeMeetingTopicAddDto, BcmCommitteeMeetingTopicEditDto> //CommitteeMeetingTopic 
    {
    }

}
