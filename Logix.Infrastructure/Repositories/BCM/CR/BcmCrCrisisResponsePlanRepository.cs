using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrCrisisResponsePlanRepository : GenericRepository<BcmCrCrisisResponsePlan>, IBcmCrCrisisResponsePlanRepository //BcmCrCrisisResponsePlan 
    {
        public BcmCrCrisisResponsePlanRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
