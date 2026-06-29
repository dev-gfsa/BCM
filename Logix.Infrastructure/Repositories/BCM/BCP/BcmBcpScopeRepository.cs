using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeRepository : GenericRepository<BcmBcpScope>, IBcmBcpScopeRepository //BcmBcpScope 
    {
        public BcmBcpScopeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
