using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationProActivityRepository : GenericRepository<BcmApplicationProActivity>, IBcmApplicationProActivityRepository //Application 
    {
        public BcmApplicationProActivityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
