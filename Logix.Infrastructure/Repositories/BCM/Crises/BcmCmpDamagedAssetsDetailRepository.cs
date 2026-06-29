using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpDamagedAssetsDetailRepository : GenericRepository<BcmCmpDamagedAssetsDetail>, IBcmCmpDamagedAssetsDetailRepository

    {
        public BcmCmpDamagedAssetsDetailRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
