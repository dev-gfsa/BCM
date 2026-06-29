using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpBcpotherContactRepository : GenericRepository<BcmBcpBcpotherContact>, IBcmBcpBcpotherContactRepository //BcmBcpInitialResponse 
    {
        public BcmBcpBcpotherContactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
