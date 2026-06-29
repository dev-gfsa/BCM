using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxCallTreeRepository : GenericRepository<BcmMtxCallTree>, IBcmMtxCallTreeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxCallTreeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}