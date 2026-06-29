using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrImpactsLookUpRepository : GenericRepository<BcmCrImpactsLookUp>, IBcmCrImpactsLookUpRepository //BcmCrImpactsLookUp 
    {
        public BcmCrImpactsLookUpRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
