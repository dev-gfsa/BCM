using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNcrauditorRepository : GenericRepository<BcmIapNcrauditor>, IBcmIapNcrauditorRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNcrauditorRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
