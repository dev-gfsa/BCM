using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmPolicyRepository : GenericRepository<BcmPolicy>, IBcmPolicyRepository //Policy 
    {
        public BcmPolicyRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
