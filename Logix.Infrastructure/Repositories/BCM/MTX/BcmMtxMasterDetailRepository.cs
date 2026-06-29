using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxMasterDetailRepository : GenericRepository<BcmMtxMasterDetail>, IBcmMtxMasterDetailRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxMasterDetailRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}