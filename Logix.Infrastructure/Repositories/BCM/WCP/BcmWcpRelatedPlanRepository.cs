

using Logix.Application.Interfaces.IRepositories.BCM.WCP;
using Logix.Domain.BCM.WCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.WCP

{
    public class BcmWcpRelatedPlanRepository : GenericRepository<BcmWcpRelatedPlan>, IBcmWcpRelatedPlanRepository //BcmWcpRelatedPlan 
    {
        public BcmWcpRelatedPlanRepository(ApplicationDbContext context) : base(context)
        {


        }
    }


}
