using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxCommunicationMatrixRepository : GenericRepository<BcmMtxCommunicationMatrix>, IBcmMtxCommunicationMatrixRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxCommunicationMatrixRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}