using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingRepository : GenericRepository<BcmCommitteeMeeting>, IBcmCommitteeMeetingRepository //CommitteeMeeting 
    {
        public BcmCommitteeMeetingRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
