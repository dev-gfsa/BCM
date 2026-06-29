using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpRelatedPlanRepository : GenericRepository<BcmItdrpRelatedPlan>, IBcmItdrpRelatedPlanRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpRelatedPlanRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
