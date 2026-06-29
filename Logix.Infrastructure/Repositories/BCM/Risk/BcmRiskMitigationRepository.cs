using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskMitigationRepository : GenericRepository<BcmRiskMitigation>, IBcmRiskMitigationRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskMitigationRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
