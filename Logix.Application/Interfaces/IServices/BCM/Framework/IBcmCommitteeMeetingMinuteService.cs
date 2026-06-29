using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMeetingMinuteService : IGenericQueryService<BcmCommitteeMeetingMinuteDto, BcmCommitteeMeetingMinute>, IGenericWriteService<BcmCommitteeMeetingMinuteAddDto, BcmCommitteeMeetingMinuteEditDto> //CommitteeMeetingMinute 
    {
    }

}
