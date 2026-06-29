using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrLikelyHoodLookUpRepository : GenericRepository<BcmCrLikelyHoodLookUp>, IBcmCrLikelyHoodLookUpRepository //BcmCrImpactsLookUp 
    {
        public BcmCrLikelyHoodLookUpRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
