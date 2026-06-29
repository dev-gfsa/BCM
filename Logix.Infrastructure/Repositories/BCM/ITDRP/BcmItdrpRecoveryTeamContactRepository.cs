using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BcmItdrpRecoveryTeamContactRepository : GenericRepository<BcmItdrpRecoveryTeamContact>, IBcmItdrpRecoveryTeamContactRepository
    {
        private readonly ApplicationDbContext context;

        public BcmItdrpRecoveryTeamContactRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
