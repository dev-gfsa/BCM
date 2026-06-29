using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskControlTypeRepository : GenericRepository<BcmRiskControlType>, IBcmRiskControlTypeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskControlTypeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
