using Logix.Application.Interfaces.IRepositories.BCM.BCP;
using Logix.Domain.BCM.BCP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BcmBcpRelatedExcersiseRepository : GenericRepository<BcmBcpRelatedExcersise>, IBcmBcpRelatedExcersiseRepository //BcmBcpRelatedExcersise 
    {
        public BcmBcpRelatedExcersiseRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
