using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpScopeProRepository : GenericRepository<BcmBcpScopePro>, IBcmBcpScopeProRepository //BcmBcpCommunicationplan 
    {
        public BcmBcpScopeProRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
