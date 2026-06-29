using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmEmployeeRepository : GenericRepository<BcmEmployee>, IBcmEmployeeRepository //Employee 
    {
        public BcmEmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
