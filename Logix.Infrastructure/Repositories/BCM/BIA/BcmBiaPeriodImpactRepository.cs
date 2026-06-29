using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaPeriodImpactRepository : GenericRepository<BcmBiaPeriodImpact>, IBcmBiaPeriodImpactRepository //BiaPeriodImpact 
    {
        public BcmBiaPeriodImpactRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
