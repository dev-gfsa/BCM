using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmPlansRepository : GenericRepository<BcmPlans>, IBcmPlansRepository //BcmPlan 
    {
        public BcmPlansRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
