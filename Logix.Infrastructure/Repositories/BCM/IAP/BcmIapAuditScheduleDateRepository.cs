using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditScheduleDateRepository : GenericRepository<BcmIapAuditScheduleDate>, IBcmIapAuditScheduleDateRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditScheduleDateRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
