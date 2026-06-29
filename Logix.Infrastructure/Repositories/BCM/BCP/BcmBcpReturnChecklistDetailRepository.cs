using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpReturnChecklistDetailRepository : GenericRepository<BcmBcpReturnChecklistDetail>, IBcmBcpReturnChecklistDetailRepository //BcmBcpReturnChecklistDetail 
    {
        public BcmBcpReturnChecklistDetailRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
