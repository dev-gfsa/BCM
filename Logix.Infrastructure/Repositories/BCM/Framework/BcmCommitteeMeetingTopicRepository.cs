using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingTopicRepository : GenericRepository<BcmCommitteeMeetingTopic>, IBcmCommitteeMeetingTopicRepository //CommitteeMeetingTopic 
    {
        public BcmCommitteeMeetingTopicRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
