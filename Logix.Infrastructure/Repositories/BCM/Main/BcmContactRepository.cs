using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmContactRepository : GenericRepository<BcmContact>, IBcmContactRepository //Contact 
    {
        public BcmContactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
