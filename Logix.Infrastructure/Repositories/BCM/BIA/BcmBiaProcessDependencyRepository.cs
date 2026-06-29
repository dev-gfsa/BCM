using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaProcessDependencyRepository : GenericRepository<BcmBiaProcessDependency>, IBcmBiaProcessDependencyRepository //BiaProcessDependency 
    {
        public BcmBiaProcessDependencyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
