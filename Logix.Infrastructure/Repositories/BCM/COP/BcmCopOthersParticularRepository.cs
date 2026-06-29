using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.COP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopOthersParticularRepository : GenericRepository<BcmCopOthersParticular>, IBcmCopOthersParticularRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopOthersParticularRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
