using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.OCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopExternalServiceProviderRepository : GenericRepository<BcmCopExternalServiceProvider>, IBcmCopExternalServiceProviderRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopExternalServiceProviderRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
