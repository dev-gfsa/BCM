using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Domain.BCM.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Main
{
    public class BcmApplicationDepartmentRepository : GenericRepository<BcmApplicationDepartment>, IBcmApplicationDepartmentRepository //Application 
    {
        public BcmApplicationDepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
