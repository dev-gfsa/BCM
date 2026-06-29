

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpExternalDependencyRepository : GenericRepository<BcmFrpExternalDependency>,
       IBcmFrpExternalDependencyRepository //BcmFrpExternalDependency 
    {
        public BcmFrpExternalDependencyRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
