using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanLocationRepository : GenericRepository<BcmBcpPlanLocation>, IBcmBcpPlanLocationRepository //BcpPlanLocation 
    {
        public BcmBcpPlanLocationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
