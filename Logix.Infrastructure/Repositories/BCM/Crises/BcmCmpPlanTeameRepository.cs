using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpPlanTeameRepository : GenericRepository<BcmCmpPlanTeam>, IBcmCmpPlanTeamRepository

    {
        public BcmCmpPlanTeameRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
