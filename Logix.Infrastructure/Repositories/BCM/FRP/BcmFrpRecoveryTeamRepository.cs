

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRecoveryTeamRepository : GenericRepository<BcmFrpRecoveryTeam>,
       IBcmFrpRecoveryTeamRepository //BcmFrpRecoveryTeam 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpRecoveryTeamRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
