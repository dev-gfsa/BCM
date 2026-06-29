using Logix.Application.Interfaces.IRepositories.BCM.IAP;
using Logix.Domain.BCM.IAP;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIapFunctionDepartmentRepository : GenericRepository<BcmIapFunctionDepartment>, IBcmIapFunctionDepartmentRepository
    {
        private readonly ApplicationDbContext context;

        public BcmIapFunctionDepartmentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

    }

}
