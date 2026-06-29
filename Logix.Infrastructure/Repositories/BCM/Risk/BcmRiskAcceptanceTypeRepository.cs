using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskAcceptanceTypeRepository : GenericRepository<BcmRiskAcceptanceType>, IBcmRiskAcceptanceTypeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskAcceptanceTypeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
