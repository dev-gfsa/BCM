

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRecoverPlanRepository : GenericRepository<BcmFrpRecoverPlan>,
      IBcmFrpRecoverPlanRepository //BcmFrpRecoverPlan 
    {
        public BcmFrpRecoverPlanRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
