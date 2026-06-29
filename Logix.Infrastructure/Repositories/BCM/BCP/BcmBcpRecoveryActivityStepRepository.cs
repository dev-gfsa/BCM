using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRecoveryActivityStepRepository : GenericRepository<BcmBcpRecoveryActivityStep>, IBcmBcpRecoveryActivityStepRepository //BcpRecoveryActivityStep 
    {
        public BcmBcpRecoveryActivityStepRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
