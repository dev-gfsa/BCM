using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaImprovementActionPlanPrepareRepository : GenericRepository<BcmBcaImprovementActionPlanPrepare>, IBcmBcaImprovementActionPlanPrepareRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaImprovementActionPlanPrepareRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
