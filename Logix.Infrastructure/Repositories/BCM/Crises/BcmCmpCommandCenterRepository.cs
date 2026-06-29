using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpCommandCenterRepository : GenericRepository<BcmCmpCommandCenter>, IBcmCmpCommandCenterRepository

    {
        public BcmCmpCommandCenterRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
