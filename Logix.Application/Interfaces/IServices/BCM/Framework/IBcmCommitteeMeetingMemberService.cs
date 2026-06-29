using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMeetingMemberService : IGenericQueryService<BcmCommitteeMeetingMemberDto, BcmCommitteeMeetingMember>, IGenericWriteService<BcmCommitteeMeetingMemberAddDto, BcmCommitteeMeetingMemberEditDto> //CommitteeMeetingMember 
    {
    }

}
