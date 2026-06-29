using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRelatedPolicyRepository : GenericRepository<BcmRiskRelatedPolicy>, IBcmRiskRelatedPolicyRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskRelatedPolicyRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
