using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.COP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopProposalParticularRepository : GenericRepository<BcmCopProposalParticular>, IBcmCopProposalParticularRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopProposalParticularRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
