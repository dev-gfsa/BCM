using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpWarningandCommunicatioPlanRepository : GenericRepository<BcmCmpWarningandCommunicatioPlan>, IBcmCmpWarningandCommunicatioPlanRepository

    {
        public BcmCmpWarningandCommunicatioPlanRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
