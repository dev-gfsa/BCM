using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaBFOptionDetailRepository : GenericRepository<BcmBiaBFOptionDetail>, IBcmBiaBFOptionDetailRepository //BiaBFOptionDetail 
    {
        public BcmBiaBFOptionDetailRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
