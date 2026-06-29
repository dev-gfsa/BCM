using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskMitigationPlanStatusRepository : GenericRepository<BcmRiskMitigationPlanStatus>, IBcmRiskMitigationPlanStatusRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskMitigationPlanStatusRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
