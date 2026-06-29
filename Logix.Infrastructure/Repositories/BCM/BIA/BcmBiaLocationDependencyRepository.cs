using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaLocationDependencyRepository : GenericRepository<BcmBiaLocationDependency>, IBcmBiaLocationDependencyRepository //BiaLocationDependency 
    {
        public BcmBiaLocationDependencyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
