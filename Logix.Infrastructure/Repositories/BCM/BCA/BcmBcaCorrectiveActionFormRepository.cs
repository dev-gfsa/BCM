using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCM.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaCorrectiveActionFormRepository : GenericRepository<BcmBcaCorrectiveActionForm>, IBcmBcaCorrectiveActionFormRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaCorrectiveActionFormRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
