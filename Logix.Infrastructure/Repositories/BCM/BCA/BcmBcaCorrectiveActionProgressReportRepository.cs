using Logix.Application.Interfaces.IRepositories.BCA;
using Logix.Domain.BCA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.IMP
{
    public class BcmBcaCorrectiveActionProgressReportRepository : GenericRepository<BcmBcaCorrectiveActionProgressReport>, IBcmBcaCorrectiveActionProgressReportRepository
    {
        private readonly ApplicationDbContext context;

        public BcmBcaCorrectiveActionProgressReportRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
