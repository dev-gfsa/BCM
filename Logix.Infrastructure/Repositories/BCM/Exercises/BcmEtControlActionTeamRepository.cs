
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtControlActionTeamRepository : GenericRepository<BcmEtControlActionTeam>, IBcmEtControlActionTeamRepository

    {
        public BcmEtControlActionTeamRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



