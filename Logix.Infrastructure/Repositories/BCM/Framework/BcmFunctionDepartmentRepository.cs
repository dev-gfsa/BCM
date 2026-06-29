using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmFunctionDepartmentRepository : GenericRepository<BcmFunctionDepartment>, IBcmFunctionDepartmentRepository //FunctionDepartment 
    {
        public BcmFunctionDepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
