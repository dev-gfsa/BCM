using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpServicesandAppRepository : GenericRepository<BcmItdrpServicesandApp>, IBcmItdrpServicesandAppRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpServicesandAppRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
