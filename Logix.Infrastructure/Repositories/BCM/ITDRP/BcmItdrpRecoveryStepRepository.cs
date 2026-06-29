using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpRecoveryStepRepository : GenericRepository<BcmItdrpRecoveryStep>, IBcmItdrpRecoveryStepRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpRecoveryStepRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
