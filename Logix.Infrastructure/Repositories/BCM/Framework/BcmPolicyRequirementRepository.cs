using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmPolicyRequirementRepository : GenericRepository<BcmPolicyRequirement>, IBcmPolicyRequirementRepository //PolicyRequirement 
    {
        public BcmPolicyRequirementRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
