using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeAppRepository : GenericRepository<BcmBcpScopeApp>, IBcmBcpScopeAppRepository //BcmBcpCommunicationplan 
    {
        public BcmBcpScopeAppRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
