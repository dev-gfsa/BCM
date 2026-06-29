using Logix.Application.Interfaces.IRepositories.BCM.Pro;
using Logix.Domain.BCM.Pro;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Pro
{
    public class BcmProActivityRepository : GenericRepository<BcmProActivity>, IBcmProActivityRepository //Activity 
    {
        public BcmProActivityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
