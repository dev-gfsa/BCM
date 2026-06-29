using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpPlanRepository : GenericRepository<BcmItdrpPlan>, IBcmItdrpPlanRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpPlanRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
