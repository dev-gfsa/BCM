using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmTeamPositionRepository : GenericRepository<BcmTeamPosition>, IBcmTeamPositionRepository //TeamPosition 
    {
        public BcmTeamPositionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
