using Logix.Application.Interfaces.IRepositories.BCM.COP;
using Logix.Domain.BCM.OCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class BcmCopOutsourcingproposalRepository : GenericRepository<BcmCopOutsourcingproposal>, IBcmCopOutsourcingproposalRepository
    {
        private readonly ApplicationDbContext context;

        public BcmCopOutsourcingproposalRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
