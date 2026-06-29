using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeServRepository : GenericRepository<BcmBcpScopeServ>, IBcmBcpScopeServRepository //BcmBcpScopeServ 
    {
        public BcmBcpScopeServRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
