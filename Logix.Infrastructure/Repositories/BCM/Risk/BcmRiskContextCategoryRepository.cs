using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskContextCategoryRepository : GenericRepository<BcmRiskContextCategory>, IBcmRiskContextCategoryRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskContextCategoryRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
