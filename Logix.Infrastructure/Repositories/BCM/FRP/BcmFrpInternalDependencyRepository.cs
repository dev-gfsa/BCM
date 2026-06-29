

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpInternalDependencyRepository : GenericRepository<BcmFrpInternalDependency>,
        IBcmFrpInternalDependencyRepository //BcmFrpInternalDependency 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpInternalDependencyRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }

}
