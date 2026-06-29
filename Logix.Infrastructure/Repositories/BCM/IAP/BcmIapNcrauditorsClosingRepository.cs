using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNcrauditorsClosingRepository : GenericRepository<BcmIapNcrauditorsClosing>, IBcmIapNcrauditorsClosingRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNcrauditorsClosingRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
