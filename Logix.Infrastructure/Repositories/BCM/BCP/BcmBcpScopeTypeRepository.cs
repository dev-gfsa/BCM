using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeTypeRepository : GenericRepository<BcmBcpScopeType>, IBcmBcpScopeTypeRepository //BcpScopeType 
    {
        public BcmBcpScopeTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
