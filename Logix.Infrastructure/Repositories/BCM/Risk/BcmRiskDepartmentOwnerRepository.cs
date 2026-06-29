using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskDepartmentOwnerRepository : GenericRepository<BcmRiskDepartmentOwner>, IBcmRiskDepartmentOwnerRepository
    {
        private readonly ApplicationDbContext context;

        public BcmRiskDepartmentOwnerRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
