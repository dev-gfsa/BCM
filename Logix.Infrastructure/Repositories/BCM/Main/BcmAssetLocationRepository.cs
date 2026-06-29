using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmAssetLocationRepository : GenericRepository<BcmAssetLocation>, IBcmAssetLocationRepository //AssetLocation 
    {
        public BcmAssetLocationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
