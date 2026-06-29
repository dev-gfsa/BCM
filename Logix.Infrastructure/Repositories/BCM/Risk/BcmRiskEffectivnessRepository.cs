using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskEffectivnessRepository : GenericRepository<BcmRiskEffectivness>, IBcmRiskEffectivnessRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskEffectivnessRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
