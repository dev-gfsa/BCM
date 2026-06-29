using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpInitialResponseRepository : GenericRepository<BcmBcpInitialResponse>, IBcmBcpInitialResponseRepository //BcmBcpInitialResponse 
    {
        public BcmBcpInitialResponseRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
