using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationContactRepository : GenericRepository<BcmApplicationContact>, IBcmApplicationContactRepository //Application 
    {
        public BcmApplicationContactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
