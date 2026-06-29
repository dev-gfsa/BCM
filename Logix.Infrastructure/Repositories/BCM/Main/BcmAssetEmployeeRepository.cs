using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmAssetEmployeeRepository : GenericRepository<BcmAssetEmployee>, IBcmAssetEmployeeRepository //AssetEmployee
    {
        public BcmAssetEmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
