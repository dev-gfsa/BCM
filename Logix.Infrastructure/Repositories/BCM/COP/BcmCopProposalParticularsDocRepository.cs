using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.COP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopProposalParticularsDocRepository : GenericRepository<BcmCopProposalParticularsDoc>, IBcmCopProposalParticularsDocRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopProposalParticularsDocRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
