using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmReturnChecklistRepository : GenericRepository<BcmReturnChecklist>, IBcmReturnChecklistRepository //ReturnChecklist 
    {
        public BcmReturnChecklistRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
