using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapNonConfirmityReportRepository : GenericRepository<BcmIapNonConfirmityReport>, IBcmIapNonConfirmityReportRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapNonConfirmityReportRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
