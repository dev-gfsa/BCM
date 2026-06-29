using Logix.Application.Interfaces.IRepositories.BCM.MTX;
using Logix.Domain.BCM.MTX;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxCompetenceMatrixRepository : GenericRepository<BcmMtxCompetenceMatrix>, IBcmMtxCompetenceMatrixRepository
    {
        private readonly ApplicationDbContext context;

        public BcmMtxCompetenceMatrixRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}