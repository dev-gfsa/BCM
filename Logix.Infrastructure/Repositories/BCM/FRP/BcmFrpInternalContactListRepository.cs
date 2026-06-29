

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpInternalContactListRepository : GenericRepository<BcmFrpInternalContactList>,
       IBcmFrpInternalContactListRepository //BcmFrpFunctionProcess 
    {
        public BcmFrpInternalContactListRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
