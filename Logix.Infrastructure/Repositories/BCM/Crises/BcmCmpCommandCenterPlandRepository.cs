using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCommandCenterPlandRepository : GenericRepository<BcmCmpCommandCenterPland>, IBcmCmpCommandCenterPlandRepository

    {
        public BcmCmpCommandCenterPlandRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
