using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmVendorVendorServicingRepository : GenericRepository<BcmVendorVendorServicing>, IBcmVendorVendorServicingRepository //VendorVendorServicing
    {
        public BcmVendorVendorServicingRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
