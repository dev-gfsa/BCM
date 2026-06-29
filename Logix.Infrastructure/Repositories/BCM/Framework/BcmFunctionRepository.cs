using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmFunctionRepository : GenericRepository<BcmFunction>, IBcmFunctionRepository //Function 
    {
        public BcmFunctionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
