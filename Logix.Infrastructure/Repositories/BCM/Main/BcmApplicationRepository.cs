using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationRepository : GenericRepository<BcmApplication>, IBcmApplicationRepository //Application 
    {
        public BcmApplicationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
