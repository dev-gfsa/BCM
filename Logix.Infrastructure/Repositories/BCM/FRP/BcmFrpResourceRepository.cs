

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpResourceRepository : GenericRepository<BcmFrpResource>,
       IBcmFrpResourceRepository //BcmFrpExternalDependency 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpResourceRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
    }
}
