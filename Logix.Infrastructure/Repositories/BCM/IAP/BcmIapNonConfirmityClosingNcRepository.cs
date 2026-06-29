using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNonConfirmityClosingNcRepository : GenericRepository<BcmIapNonConfirmityClosingNc>, IBcmIapNonConfirmityClosingNcRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNonConfirmityClosingNcRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
