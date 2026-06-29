using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpOtherRequiredPlansActivatedPlanRepository : GenericRepository<BcmCmpOtherRequiredPlansActivatedPlan>, IBcmCmpOtherRequiredPlansActivatedPlanRepository

    {
        public BcmCmpOtherRequiredPlansActivatedPlanRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
