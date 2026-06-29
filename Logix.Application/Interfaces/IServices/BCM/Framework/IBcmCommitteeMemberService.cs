using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmCommitteeMemberService : IGenericQueryService<BcmCommitteeMemberDto, BcmCommitteeMember>, IGenericWriteService<BcmCommitteeMemberAddDto, BcmCommitteeMemberEditDto> //CommitteeMember 
    {
    }

}
