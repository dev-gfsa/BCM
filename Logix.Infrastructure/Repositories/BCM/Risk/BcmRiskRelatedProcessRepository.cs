using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRelatedProcessRepository : GenericRepository<BcmRiskRelatedProcess>, IBcmRiskRelatedProcessRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskRelatedProcessRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
