using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmVendorServicingRepository : GenericRepository<BcmVendorServicing>, IBcmVendorServicingRepository //BcmVendorServicing 
    {
        public BcmVendorServicingRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
