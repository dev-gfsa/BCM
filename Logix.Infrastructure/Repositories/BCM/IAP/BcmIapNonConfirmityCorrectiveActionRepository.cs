using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNonConfirmityCorrectiveActionRepository : GenericRepository<BcmIapNonConfirmityCorrectiveAction>, IBcmIapNonConfirmityCorrectiveActionRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNonConfirmityCorrectiveActionRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
