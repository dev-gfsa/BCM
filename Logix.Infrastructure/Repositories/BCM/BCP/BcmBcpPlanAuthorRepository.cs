using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpPlanAuthorRepository : GenericRepository<BcmBcpPlanAuthor>, IBcmBcpPlanAuthorRepository //BcpPlanAuthor 
    {
        public BcmBcpPlanAuthorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
