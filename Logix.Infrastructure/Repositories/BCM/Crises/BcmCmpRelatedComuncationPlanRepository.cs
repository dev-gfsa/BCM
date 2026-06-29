using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpRelatedComuncationPlanRepository : GenericRepository<BcmCmpRelatedComuncationPlan>, IBcmCmpRelatedComuncationPlanRepository

    {
        public BcmCmpRelatedComuncationPlanRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
