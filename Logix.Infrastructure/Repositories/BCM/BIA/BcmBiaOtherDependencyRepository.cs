using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaOtherDependencyRepository : GenericRepository<BcmBiaOtherDependency>, IBcmBiaOtherDependencyRepository //BiaOtherDependency 
    {
        public BcmBiaOtherDependencyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
