using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeVendorRepository : GenericRepository<BcmBcpScopeVendor>, IBcmBcpScopeVendorRepository //BcmBcpScopeServ 
    {
        public BcmBcpScopeVendorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
