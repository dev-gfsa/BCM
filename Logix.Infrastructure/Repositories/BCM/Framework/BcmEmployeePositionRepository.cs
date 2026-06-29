using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmEmployeePositionRepository : GenericRepository<BcmEmployeePosition>, IBcmEmployeePositionRepository //EmployeePosition 
    {
        public BcmEmployeePositionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
