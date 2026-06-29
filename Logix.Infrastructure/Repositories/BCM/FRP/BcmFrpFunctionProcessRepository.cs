

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpFunctionProcessRepository : GenericRepository<BcmFrpFunctionProcess>,
       IBcmFrpFunctionProcessRepository //BcmFrpFunctionProcess 
    {
        public BcmFrpFunctionProcessRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
