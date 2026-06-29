

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpRecoveryScenarioRepository : GenericRepository<BcmFrpRecoveryScenario>, IBcmFrpRecoveryScenarioRepository //BcmFrpRecoveryScenario 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpRecoveryScenarioRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
