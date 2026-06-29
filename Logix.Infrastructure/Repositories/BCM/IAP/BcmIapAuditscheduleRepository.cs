using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditscheduleRepository : GenericRepository<BcmIapAuditschedule>, IBcmIapAuditscheduleRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditscheduleRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
