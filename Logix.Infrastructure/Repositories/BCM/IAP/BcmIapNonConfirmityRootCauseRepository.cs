using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNonConfirmityRootCauseRepository : GenericRepository<BcmIapNonConfirmityRootCause>, IBcmIapNonConfirmityRootCauseRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNonConfirmityRootCauseRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
