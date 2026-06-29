using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpServicesAttributeRepository : GenericRepository<BcmItdrpServicesAttribute>, IBcmItdrpServicesAttributeRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpServicesAttributeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
