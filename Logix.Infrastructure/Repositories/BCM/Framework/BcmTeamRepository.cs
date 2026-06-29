using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmTeamRepository : GenericRepository<BcmTeam>, IBcmTeamRepository //Team 
    {
        public BcmTeamRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
