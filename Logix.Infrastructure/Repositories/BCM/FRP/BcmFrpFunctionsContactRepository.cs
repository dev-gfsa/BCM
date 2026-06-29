

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpFunctionsContactRepository : GenericRepository<BcmFrpFunctionsContact>,
       IBcmFrpFunctionsContactRepository //BcmFrpExternalDependency 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpFunctionsContactRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }
    }
}
