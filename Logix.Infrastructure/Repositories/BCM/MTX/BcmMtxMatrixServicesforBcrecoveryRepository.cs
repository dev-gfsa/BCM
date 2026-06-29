using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxMatrixServicesforBcrecoveryRepository : GenericRepository<BcmMtxMatrixServicesforBcrecovery>, IBcmMtxMatrixServicesforBcrecoveryRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxMatrixServicesforBcrecoveryRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}