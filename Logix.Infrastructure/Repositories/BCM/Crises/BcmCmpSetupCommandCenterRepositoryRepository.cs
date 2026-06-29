using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpSetupCommandCenterRepositoryRepository : GenericRepository<BcmCmpSetupCommandCenter>, IBcmCmpSetupCommandCenterRepository

    {
        public BcmCmpSetupCommandCenterRepositoryRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
