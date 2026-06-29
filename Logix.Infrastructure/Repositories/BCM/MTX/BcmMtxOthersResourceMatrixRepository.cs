using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxOthersResourceMatrixRepository : GenericRepository<BcmMtxOthersResourceMatrix>, IBcmMtxOthersResourceMatrixRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxOthersResourceMatrixRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}