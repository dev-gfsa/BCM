using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaImprovementActionPlanReviewerRepository : GenericRepository<BcmBcaImprovementActionPlanReviewer>, IBcmBcaImprovementActionPlanReviewerRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaImprovementActionPlanReviewerRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
