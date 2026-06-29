using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskImpactRepository : GenericRepository<BcmRiskImpact>, IBcmRiskImpactRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskImpactRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
