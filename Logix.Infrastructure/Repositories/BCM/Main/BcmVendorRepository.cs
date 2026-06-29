using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmVendorRepository : GenericRepository<BcmVendor>, IBcmVendorRepository //Vendor 
    {
        public BcmVendorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
