using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingMemberRepository : GenericRepository<BcmCommitteeMeetingMember>, IBcmCommitteeMeetingMemberRepository //CommitteeMeetingMember 
    {
        public BcmCommitteeMeetingMemberRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
