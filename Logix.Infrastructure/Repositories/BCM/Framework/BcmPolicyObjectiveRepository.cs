using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmPolicyObjectiveRepository : GenericRepository<BcmPolicyObjective>, IBcmPolicyObjectiveRepository //PolicyObjective 
    {
        public BcmPolicyObjectiveRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
