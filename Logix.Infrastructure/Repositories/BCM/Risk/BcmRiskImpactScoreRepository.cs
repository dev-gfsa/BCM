using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskImpactScoreRepository : GenericRepository<BcmRiskImpactScore>, IBcmRiskImpactScoreRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskImpactScoreRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
