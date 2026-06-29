using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditDateRepository : GenericRepository<BcmIapAuditDate>, IBcmIapAuditDateRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditDateRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
