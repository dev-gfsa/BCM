using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpPlanRelatedCriseEventRepository : GenericRepository<BcmItdrpPlanRelatedCriseEvent>, IBcmItdrpPlanRelatedCriseEventRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpPlanRelatedCriseEventRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
