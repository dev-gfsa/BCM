using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmPositionRepository : GenericRepository<BcmPosition>, IBcmPositionRepository //Position 
    {
        public BcmPositionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
