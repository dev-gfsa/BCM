using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingMinuteRepository : GenericRepository<BcmCommitteeMeetingMinute>, IBcmCommitteeMeetingMinuteRepository //CommitteeMeetingMinute 
    {
        public BcmCommitteeMeetingMinuteRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
