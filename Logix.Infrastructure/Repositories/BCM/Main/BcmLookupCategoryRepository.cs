using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmLookupCategoryRepository : GenericRepository<BcmLookupCategory>, IBcmLookupCategoryRepository //LookupCategory 
    {
        public BcmLookupCategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
