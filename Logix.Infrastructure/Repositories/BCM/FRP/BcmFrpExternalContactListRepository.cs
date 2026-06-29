

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpExternalContactListRepository : GenericRepository<BcmFrpExternalContactList>,
       IBcmFrpExternalContactListRepository //BcmFrpFunctionProcess 
    {
        public BcmFrpExternalContactListRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
