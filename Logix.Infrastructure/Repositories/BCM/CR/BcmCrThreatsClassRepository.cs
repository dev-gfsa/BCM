using Logix.Application.Interfaces.IRepositories.BCM.CR;
using Logix.Domain.BCM.BCM_CR;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BcmCrThreatsClassRepository : GenericRepository<BcmCrThreatsClass>, IBcmCrThreatsClassRepository //BcmCrThreatsClass 
    {
        public BcmCrThreatsClassRepository(ApplicationDbContext context) : base(context)
        {


        }
    }
}
