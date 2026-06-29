using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpAssetTypeRepository : GenericRepository<BcmCmpAssetType>, IBcmCmpAssetTypeRepository

    {
        public BcmCmpAssetTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
