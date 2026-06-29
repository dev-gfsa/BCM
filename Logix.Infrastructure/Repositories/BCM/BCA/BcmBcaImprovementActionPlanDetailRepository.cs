using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaImprovementActionPlanDetailRepository : GenericRepository<BcmBcaImprovementActionPlanDetail>, IBcmBcaImprovementActionPlanDetailRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaImprovementActionPlanDetailRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
