

using Logix.Application.Interfaces.IRepositories.BCM.FRP;
using Logix.Domain.BCM.FRP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.FRP

{
    public class BcmFrpScenarioActivityRepository : GenericRepository<BcmFrpScenarioActivity>,
       IBcmFrpScenarioActivityRepository //BcmFrpScenarioActivity 
    {
        private readonly ApplicationDbContext context;
        public BcmFrpScenarioActivityRepository(ApplicationDbContext context) : base(context)
        {

            this.context = context;
        }

    }
}
