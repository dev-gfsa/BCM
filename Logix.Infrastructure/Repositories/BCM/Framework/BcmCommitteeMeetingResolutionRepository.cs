using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmCommitteeMeetingResolutionRepository : GenericRepository<BcmCommitteeMeetingResolution>, IBcmCommitteeMeetingResolutionRepository //CommitteeMeetingResolution 
    {
        public BcmCommitteeMeetingResolutionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
