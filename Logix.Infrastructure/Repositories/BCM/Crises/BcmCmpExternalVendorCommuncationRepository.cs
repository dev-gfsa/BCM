using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpExternalVendorCommuncationRepository : GenericRepository<BcmCmpExternalVendorCommuncation>, IBcmCmpExternalVendorCommuncationRepository

    {
        public BcmCmpExternalVendorCommuncationRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
