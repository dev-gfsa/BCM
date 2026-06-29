using Logix.Application.Interfaces.IRepositories.BCM.CM;
using Logix.Domain.BCM.CM;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BcmCmRequiredActionPlanRepository : GenericRepository<BcmCmRequiredActionPlan>, IBcmCmRequiredActionPlanRepository
    {
        public BcmCmRequiredActionPlanRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
