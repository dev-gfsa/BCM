using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskLikelyhoodRepository : GenericRepository<BcmRiskLikelyhood>, IBcmRiskLikelyhoodRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskLikelyhoodRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
