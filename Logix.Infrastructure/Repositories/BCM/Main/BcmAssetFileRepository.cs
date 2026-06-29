using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmAssetFileRepository : GenericRepository<BcmAssetFile>, IBcmAssetFileRepository //AssetFile
    {
        public BcmAssetFileRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
