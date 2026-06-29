
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtRolePlayOutTeamRepository : GenericRepository<BcmEtRolePlayOutTeam>, IBcmEtRolePlayOutTeamRepository

    {
        public BcmEtRolePlayOutTeamRepository(ApplicationDbContext context) : base(context)
        {

        }

    }
}



