using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMemberRepository : GenericRepository<BcmCommitteeMember>, IBcmCommitteeMemberRepository //CommitteeMember 
    {
        public BcmCommitteeMemberRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
