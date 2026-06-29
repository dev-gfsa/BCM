using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpPeriodicRecoverTestsTypeRepository : GenericRepository<BcmItdrpPeriodicRecoverTestsType>, IBcmItdrpPeriodicRecoverTestsTypeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpPeriodicRecoverTestsTypeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
