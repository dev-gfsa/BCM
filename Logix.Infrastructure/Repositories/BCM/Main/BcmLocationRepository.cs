using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmLocationRepository : GenericRepository<BcmLocation>, IBcmLocationRepository //BcmLocation 
    {
        public BcmLocationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
