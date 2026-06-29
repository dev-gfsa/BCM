using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanRepository : GenericRepository<BcmBcpPlan>, IBcmBcpPlanRepository //BcpPlan 
    {
        public BcmBcpPlanRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
