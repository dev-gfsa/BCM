using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapInternalauditorRepository : GenericRepository<BcmIapInternalauditor>, IBcmIapInternalauditorRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapInternalauditorRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
