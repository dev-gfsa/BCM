using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrThreatsScenarioRepository : GenericRepository<BcmCrThreatsScenario>, IBcmCrThreatsScenarioRepository //BcmCrThreatsSource 
    {
        public BcmCrThreatsScenarioRepository(ApplicationDbContext context) : base(context)
        {


        }
    }

}
