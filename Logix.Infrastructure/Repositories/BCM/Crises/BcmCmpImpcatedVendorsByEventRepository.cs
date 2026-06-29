using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpImpcatedVendorsByEventRepository : GenericRepository<BcmCmpImpcatedVendorsByEvent>, IBcmCmpImpcatedVendorsByEventRepository
    {
        public BcmCmpImpcatedVendorsByEventRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
