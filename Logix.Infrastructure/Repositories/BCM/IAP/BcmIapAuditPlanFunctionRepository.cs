using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditPlanFunctionRepository : GenericRepository<BcmIapAuditPlanFunction>, IBcmIapAuditPlanFunctionRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditPlanFunctionRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
