using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapAuditCheckListRepository : GenericRepository<BcmIapAuditCheckList>, IBcmIapAuditCheckListRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapAuditCheckListRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
