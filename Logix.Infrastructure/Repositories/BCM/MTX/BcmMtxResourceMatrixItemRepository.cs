using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxResourceMatrixItemRepository : GenericRepository<BcmMtxResourceMatrixItem>, IBcmMtxResourceMatrixItemRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxResourceMatrixItemRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}