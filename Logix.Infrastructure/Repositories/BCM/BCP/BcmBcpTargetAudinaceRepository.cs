using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpTargetAudinaceRepository : GenericRepository<BcmBcpTargetAudinace>, IBcmBcpTargetAudinaceRepository //BcmBcpTargetAudinace 
    {
        public BcmBcpTargetAudinaceRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
