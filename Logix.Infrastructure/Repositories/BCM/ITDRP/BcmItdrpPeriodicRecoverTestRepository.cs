using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpPeriodicRecoverTestRepository : GenericRepository<BcmItdrpPeriodicRecoverTest>, IBcmItdrpPeriodicRecoverTestRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpPeriodicRecoverTestRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
