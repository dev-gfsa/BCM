using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCrisisManagementPlanRepository : GenericRepository<BcmCmpCrisisManagementPlan>, IBcmCmpCrisisManagementPlanRepository
    {
        public BcmCmpCrisisManagementPlanRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
