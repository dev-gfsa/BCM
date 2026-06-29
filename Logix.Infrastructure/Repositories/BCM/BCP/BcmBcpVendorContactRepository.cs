using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpVendorContactRepository : GenericRepository<BcmBcpVendorContact>, IBcmBcpVendorContactRepository //BcmBcpVendorContact 
    {
        public BcmBcpVendorContactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
