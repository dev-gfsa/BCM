using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaImprovementActionPlanRepository : GenericRepository<BcmBcaImprovementActionPlan>, IBcmBcaImprovementActionPlanRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaImprovementActionPlanRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
