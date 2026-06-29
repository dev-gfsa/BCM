using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditPlanRepository : GenericRepository<BcmIapAuditPlan>, IBcmIapAuditPlanRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditPlanRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
