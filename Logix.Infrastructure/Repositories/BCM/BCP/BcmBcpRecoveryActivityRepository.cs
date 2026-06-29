using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRecoveryActivityRepository : GenericRepository<BcmBcpRecoveryActivity>, IBcmBcpRecoveryActivityRepository //BcpRecoveryActivity 
    {
        public BcmBcpRecoveryActivityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
