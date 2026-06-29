using Logix.Application.Interfaces.IRepositories.BCM.Pro;
using Logix.Domain.BCM.Pro;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Pro
{
    public class BcmProActivityOwnerRepository : GenericRepository<BcmProActivityOwner>, IBcmProActivityOwnerRepository //ProActivityOwner 
    {
        public BcmProActivityOwnerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
