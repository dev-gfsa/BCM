using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaImpactPeriodRepository : GenericRepository<BcmBiaImpactPeriod>, IBcmBiaImpactPeriodRepository //BiaImpactPeriod 
    {
        public BcmBiaImpactPeriodRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
