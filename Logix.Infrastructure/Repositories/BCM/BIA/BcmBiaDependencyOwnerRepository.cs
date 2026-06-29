using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaDependencyOwnerRepository : GenericRepository<BcmBiaDependencyOwner>, IBcmBiaDependencyOwnerRepository //BiaDependencyOwner 
    {
        public BcmBiaDependencyOwnerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
