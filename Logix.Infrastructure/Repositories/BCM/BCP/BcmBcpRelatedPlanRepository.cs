using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRelatedPlanRepository : GenericRepository<BcmBcpRelatedPlan>, IBcmBcpRelatedPlanRepository //BcmBcpRelatedPlan 
    {
        public BcmBcpRelatedPlanRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
