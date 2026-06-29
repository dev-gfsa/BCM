using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmLookupDataRepository : GenericRepository<BcmLookupData>, IBcmLookupDataRepository //LookupData 
    {
        public BcmLookupDataRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
