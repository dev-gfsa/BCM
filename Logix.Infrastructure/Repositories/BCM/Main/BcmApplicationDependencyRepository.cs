using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationDependencyRepository : GenericRepository<BcmApplicationDependency>, IBcmApplicationDependencyRepository //Application 
    {
        public BcmApplicationDependencyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
