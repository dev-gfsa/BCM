using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRecoveryStepTeamRepository : GenericRepository<BcmBcpRecoveryStepTeam>, IBcmBcpRecoveryStepTeamRepository //BcpRecoveryStepTeam 
    {
        public BcmBcpRecoveryStepTeamRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
