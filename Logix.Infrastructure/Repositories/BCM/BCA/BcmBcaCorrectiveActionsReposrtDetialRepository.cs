using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCM.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaCorrectiveActionsReposrtDetialRepository : GenericRepository<BcmBcaCorrectiveActionsReposrtDetial>, IBcmBcaCorrectiveActionsReposrtDetialRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaCorrectiveActionsReposrtDetialRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
